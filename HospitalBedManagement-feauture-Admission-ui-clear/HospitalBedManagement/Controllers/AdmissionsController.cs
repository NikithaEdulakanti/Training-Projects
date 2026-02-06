using Microsoft.AspNetCore.Mvc;
using HospitalBedManagement.Models;
using HospitalBedManagement.Services;
using HospitalBedManagement.ViewModels;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using HospitalBedManagement.Hubs;
using System.Security.Claims;

namespace HospitalBedManagement.Controllers
{
    [Authorize]
    public class AdmissionsController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ResilientHospitalService _service;
        private readonly IHubContext<BedHub> _hubContext;

        public AdmissionsController(HospitalDbContext context, ResilientHospitalService service, IHubContext<BedHub> hubContext)
        {
            _context = context;
            _service = service;
            _hubContext = hubContext;
        }

        [HttpPost]
        public async Task<IActionResult> Create(Admission admission, string? bedLocation)
        {
            if (admission.Patient == null)
            {
                TempData["Error"] = "Patient data is missing.";
                return RedirectToReferer();
            }

            if (admission.PredictedDischargeDate <= DateTime.UtcNow.Date)
            {
                ModelState.AddModelError("PredictedDischargeDate", "Predicted discharge date must be in the future.");
            }

            if (!ModelState.IsValid)
            {
                var errors = string.Join(" ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage));
                TempData["Error"] = $"Validation failed: {errors}";
                return RedirectToReferer();
            }

            if (admission.BedId == -1)
            {
                // General Waitlist
                return await AddToWaitlist(admission.Patient, null, bedLocation);
            }

            try
            {
                await _service.AdmitPatientAsync(admission);
                TempData["Success"] = $"Patient {admission.Patient.Name} admitted successfully.";
                return RedirectToReferer();
            }
            catch (BedOccupiedException)
            {
               // In case of a rare race where the bed became occupied between the status check and commit
               // Add to waiting list for this bed
               return await AddToWaitlist(admission.Patient, admission.BedId, bedLocation);
            }
            catch (Exception ex)
            {
               TempData["Error"] = $"Error admitting patient: {ex.Message}";
               return RedirectToReferer();
            }
        }

        private async Task<IActionResult> AddToWaitlist(Patient patient, int? preferredBedId, string? bedLocation = null)
        {
            // Identify patient: prefer ContactNumber when available, then name fallback
            bool hasContact = !string.IsNullOrWhiteSpace(patient.ContactNumber);

            WaitingListEntry? existing = null;

            if (preferredBedId.HasValue)
            {
                existing = await _context.WaitingList
                    .FirstOrDefaultAsync(w => w.PreferredBedId == preferredBedId && 
                                             ((hasContact && w.ContactNumber == patient.ContactNumber) || w.PatientName == patient.Name));
            }
            
            if (existing != null)
            {
                TempData["Warning"] = "Patient is already on the waiting list for this bed.";
                return RedirectToReferer();
            }

            // Calculate Priority Score
            int score = CalculatePriority(patient.Age, patient.MedicalCondition);

            var entry = new WaitingListEntry
            {
                PatientName = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                ContactNumber = patient.ContactNumber,
                MedicalCondition = patient.MedicalCondition,
                AddedDate = DateTime.UtcNow,
                PriorityScore = score,
                PreferredBedId = preferredBedId,
                BedLocation = bedLocation ?? (preferredBedId.HasValue ? await GetBedLocation(preferredBedId.Value) : "General Ward")
            };

            _context.WaitingList.Add(entry);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Patient added to waiting list (Position: {score}).";
            return RedirectToReferer();
        }

        private async Task<string> GetBedLocation(int bedId)
        {
            var bed = await _context.Beds.FindAsync(bedId);
            return bed != null ? $"Unit {bed.BedNumber}" : "Unknown";
        }

        private int CalculatePriority(int age, string condition)
        {
            int score = 0;
            if (age > 65 || age < 5) score += 5;
            if (condition.ToLower().Contains("trauma") || condition.ToLower().Contains("cardiac") || condition.ToLower().Contains("stroke")) score += 10;
            else if (condition.ToLower().Contains("flu") || condition.ToLower().Contains("fever")) score += 1;
            else score += 3;
            return score;
        }

        [HttpPost]
        public async Task<IActionResult> Discharge(int id)
        {
            try
            {
                var success = await _service.DischargePatientAsync(id);
                if (success)
                {
                    TempData["Success"] = "Patient discharged. Bed is now Cleaning.";
                }
                else
                {
                    TempData["Error"] = "Patient not found or already discharged.";
                }
                return RedirectToReferer();
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error discharging patient: {ex.Message}";
                return RedirectToReferer();
            }
        }
        
        [HttpPost]
        public async Task<IActionResult> MarkClean(int bedId)
        {
            var success = await _service.CompleteCleaningAsync(bedId);

            if (success)
            {
                var bed = await _context.Beds.FindAsync(bedId);
                await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
                TempData["Success"] = $"Unit {bed?.BedNumber} is now Available.";
            }
            else
            {
                // If service returns false, it wasn't cleaning/maintenance or failed
                TempData["Error"] = "Failed to update bed status.";
            }
            return RedirectToReferer();
        }

        private async Task BroadcastChangedBedsAsync()
        {
            var allBeds = await _context.Beds.ToListAsync();
            foreach (var bed in allBeds)
            {
                await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Promote(int id, int bedId)
        {
            try
            {
                var success = await _service.PromoteFromWaitlistAsync(id, bedId);
                if (success)
                {
                    return Json(new { success = true, message = "Patient allocated to unit successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to allocate patient. Unit might be occupied or entry missing." });
                }
            }
            catch (BedOccupiedException)
            {
                return Json(new { success = false, message = "The selected unit is currently occupied." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Update(int id, DateTime predictedDischargeDate, int? bedId)
        {
            try
            {
                var success = await _service.UpdateAdmissionAsync(id, predictedDischargeDate, bedId);
                if (success)
                {
                    return Json(new { success = true, message = "Patient stay updated successfully." });
                }
                else
                {
                    return Json(new { success = false, message = "Failed to update patient record." });
                }
            }
            catch (BedOccupiedException)
            {
                return Json(new { success = false, message = "The selected unit is currently occupied." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        private IActionResult RedirectToReferer()
        {
            var referer = Request.Headers["Referer"].ToString();
            if (string.IsNullOrEmpty(referer)) return RedirectToAction("Index", "Home");
            return Redirect(referer);
        }
    }
}
