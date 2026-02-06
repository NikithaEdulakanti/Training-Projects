using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using HospitalBedManagement.ViewModels;
using HospitalBedManagement.Services;
using Microsoft.AspNetCore.SignalR;
using HospitalBedManagement.Hubs;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalBedManagement.Controllers
{
    [Authorize]
    public class AdmissionsController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ResilientHospitalService _resilientService;
        private readonly IHubContext<BedHub> _hubContext;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly SmartAllocationService _smartAllocation;
        private readonly AuditService _audit;
        private readonly PatientLogService _logService;

        public AdmissionsController(
            HospitalDbContext context,
            ResilientHospitalService resilientService,
            IHubContext<BedHub> hubContext,
            IServiceScopeFactory scopeFactory,
            SmartAllocationService smartAllocation,
            AuditService audit,
            PatientLogService logService)
        {
            _context = context;
            _resilientService = resilientService;
            _hubContext = hubContext;
            _scopeFactory = scopeFactory;
            _smartAllocation = smartAllocation;
            _audit = audit;
            _logService = logService;
        }

        [HttpPost]
        public async Task<IActionResult> CreateEmergency(AdmissionViewModel model)
        {
            try 
            {
                // 1. Create Patient (Emergency Profile)
                var patient = new Patient
                {
                    FirstName = model.FirstName,
                    LastName = model.LastName ?? "Unknown", // Default if not provided
                    Age = model.Age,
                    Gender = model.Gender,
                    MedicalCondition = model.MedicalCondition,
                    Status = PatientStatus.Admitted,
                    IsEmergency = true,
                    BloodGroup = "Unknown", // Default
                    Address = "Unidentified - Emergency Admission", // Default
                    OfficialId = "EMERG-" + DateTime.Now.Ticks.ToString().Substring(10)
                };

                // 🚨 VALIDATE TRAUMA BED RESTRICTION
                var bedCheck = await _context.Beds.FindAsync(model.BedId);
                if (bedCheck != null && (bedCheck.BedNumber == "E-106" || bedCheck.BedNumber == "E-107" || bedCheck.BedNumber == "E-108"))
                {
                    var cond = model.MedicalCondition?.ToLower() ?? "";
                    bool isTrauma = cond.Contains("accident") || cond.Contains("trauma") || cond.Contains("fall") || cond.Contains("burn") || cond.Contains("injury");
                    
                    if (!isTrauma)
                    {
                        TempData["Popup"] = "RESTRICTED: Trauma beds (E-106 to E-108) are strictly for ACCIDENT & TRAUMA cases.";
                        return RedirectToReferer();
                    }
                }

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync();

                // 2. Create Admission
                // 2. Create Admission
                var indiaTime = TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

                var admission = new Admission
                {
                    PatientId = patient.Id,
                    BedId = model.BedId,
                    DoctorId = model.DoctorId, // Trauma Surgeon
                    AdmissionDate = indiaTime,
                    PredictedDischargeDate = indiaTime.AddDays(1), // Initial guess
                    IsDischarged = false
                };

                // Sync Legacy Names (Optional)
                var bed = await _context.Beds.FindAsync(model.BedId);
                var doc = await _context.Staff.FindAsync(model.DoctorId);
                if (doc != null) admission.AssignedDoctor = doc.Name;

                _context.Admissions.Add(admission);

                // 3. Update Bed Status
                if (bed != null)
                {
                    bed.Status = BedStatus.Occupied;
                    _context.Beds.Update(bed);
                }

                // 4. Create Notification / Audit
                var audit = new AuditLog
                {
                    Action = "EMERGENCY ADMISSION",
                    Details = $"Critical Patient {patient.FirstName} admitted to {bed?.BedNumber} by Dr. {doc?.Name}",
                    EntityType = "Patient",
                    EntityId = patient.Id,
                    Timestamp = DateTime.UtcNow,
                    PerformedBy = "Emergency Team"
                };
                _context.AuditLogs.Add(audit);

                await _context.SaveChangesAsync();

                TempData["Success"] = "🚨 EMERGENCY PROTOCOL ACTIVATED: Patient Admitted Successfully.";
                
                // SignalR Notification
                await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", model.BedId, "Occupied");

                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                TempData["Popup"] = $"Emergency Admission Failed: {ex.Message}";
                return RedirectToReferer();
            }
        }
        [HttpGet]
        public async Task<IActionResult> SuggestBed(string condition)
        {
            if (string.IsNullOrWhiteSpace(condition))
                return Json(new { success = false, message = "Condition required" });

            var bed = await _smartAllocation.SuggestBedAsync(condition);
            
            if (bed != null)
            {
                return Json(new { 
                    success = true, 
                    bedId = bed.Id, 
                    bedNumber = bed.BedNumber, 
                    ward = bed.Ward.ToString(),
                    reason = $"Best available bed in {bed.Ward} for condition '{condition}'" 
                });
            }

            return Json(new { success = false, message = "No optimal bed found. Assign manually." });
        }

        // ===================== CREATE FROM VIEW MODEL =====================
        [HttpPost("CreateFromView")]
        public async Task<IActionResult> CreateFromView(AdmissionViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Popup"] = "Invalid admission data.";
                return RedirectToAction("Registration", "Home");
            }

            Patient patient;

            if (model.ExistingPatientId.HasValue && model.ExistingPatientId > 0)
            {
                // Fetch Existing
                patient = await _context.Patients.FindAsync(model.ExistingPatientId.Value);
                if (patient != null)
                {
                    // Update details only if compatible or needed
                    // For now, we trust the reception data predominantly
                    patient.MedicalCondition = model.MedicalCondition;
                    patient.BloodGroup = model.BloodGroup;
                    patient.GuardianName = model.GuardianName;
                    patient.Address = model.Address;
                    
                    patient.Status = PatientStatus.Admitted;
                }
                else 
                {
                    // Fallback to new logic if ID invalid
                    patient = CreateNewPatientFromModel(model);
                }
            }
            else
            {
                patient = CreateNewPatientFromModel(model);
            }

            // Fetch Staff Names for Legacy Compatibility
            var doctor = model.DoctorId.HasValue ? await _context.Staff.FindAsync(model.DoctorId.Value) : null;
            var nurse = model.NurseId.HasValue ? await _context.Staff.FindAsync(model.NurseId.Value) : null;

            var admission = new Admission
            {
                Patient = patient,
                // If existing, link ID
                PatientId = patient.Id > 0 ? patient.Id : 0, 
                BedId = model.BedId,
                // Dates set in Create()
                
                // New Staff Binding
                DoctorId = model.DoctorId,
                NurseId = model.NurseId,

                // Legacy Field Sync
                AssignedDoctor = doctor != null ? doctor.Name : "Unassigned",
                AssignedNurse = nurse != null ? nurse.Name : "Unassigned"
            };

            // Delegate to existing logic
            return await Create(admission, (PriorityLevel)model.TriagePriority);
        }

        private Patient CreateNewPatientFromModel(AdmissionViewModel model)
        {
            // Use explicit name fields from the view model
            return new Patient
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                Age = model.Age,
                Gender = model.Gender,
                MedicalCondition = model.MedicalCondition,
                BloodGroup = model.BloodGroup,
                GuardianName = model.GuardianName,
                Address = model.Address,
                Status = PatientStatus.Admitted
            };
        }

        // ===================== CREATE =====================
        [HttpPost]
        public async Task<IActionResult> Create(Admission admission, PriorityLevel priority = PriorityLevel.Stable)
        {
            if (admission.Patient == null || !ModelState.IsValid)
            {
                TempData["Popup"] = "Invalid admission data.";
                return RedirectToReferer();
            }

            var bed = await _context.Beds.FindAsync(admission.BedId);
            if (bed == null)
            {
                TempData["Popup"] = "Selected bed not found.";
                return RedirectToReferer();
            }

            // 🚨 TRAUMA BED STRICTURE (E-106, E-107, E-108)
            // Use BedNumber check or Ward check combined with specific list
            // We know our new beds are E-106, E-107, E-108.
            var traumaBeds = new[] { "E-106", "E-107", "E-108" };
            if (traumaBeds.Contains(bed.BedNumber))
            {
                 bool isTrauma = admission.Patient.MedicalCondition?.ToLower() switch 
                {
                    string s when s.Contains("accident") || s.Contains("trauma") || s.Contains("emergency") => true,
                    _ => false
                };

                // Strict Check - remove IsEmergency bypass to enforce "Accident/Trauma" keyword even for emergency admissions
                if (!isTrauma)
                {
                     TempData["Popup"] = "RESTRICTED: Units E-106 to E-108 are reserved for ACCIDENT & TRAUMA cases only.";
                     return RedirectToReferer();
                }
            }

            // 🦠 COVID-19 Ward Restriction
            bool isCovid = admission.Patient.MedicalCondition?.ToLower() switch 
            {
                string s when s.Contains("covid") || s.Contains("corona") || s.Contains("cvoid") => true,
                _ => false
            };

            if (isCovid && bed.Ward != WardType.Isolation)
            {
                TempData["Popup"] = "VIOLATION: COVID-19 patients must be admitted to the ISOLATION WARD only.";
                return RedirectToReferer();
            }

            // ⛔ Isolation Ward Exclusivity (Reverse Rule)
            if (!isCovid && bed.Ward == WardType.Isolation)
            {
                TempData["Popup"] = "RESTRICTED ACCESS: Isolation Ward is EXCLUSIVELY for COVID-19 patients.";
                return RedirectToReferer();
            }

            // ❌ Bed not available
            if (bed.Status != BedStatus.Available)
            {
                // 🦠 COVID-19 Rule -> NO waiting list
                bool idCovidCheck = admission.Patient.MedicalCondition?.ToLower() switch 
                {
                    string s when s.Contains("covid") || s.Contains("corona") || s.Contains("cvoid") => true,
                    _ => false
                };

                if (idCovidCheck)
                {
                    TempData["Popup"] = "Critical Protocol: COVID-19 patients cannot be added to the waiting list.";
                    return RedirectToReferer();
                }

                // 🔴 Emergency -> NO waiting list
                if (bed.Ward == WardType.Emergency)
                {
                    TempData["Popup"] =
                        "Emergency bed is currently unavailable. Patient cannot be added to the waiting list.";
                    return RedirectToReferer();
                }

                bool exists = await _context.WaitingList.AnyAsync(w =>
                    w.PatientName == admission.Patient.Name &&
                    w.PreferredBedId == bed.Id);

                if (!exists)
                    await AddToWaitlist(admission.Patient, bed.Id, priority);

                TempData["Popup"] = "Bed is occupied. Patient added to waiting list.";
                return RedirectToReferer();
            }

            var indiaTime = TimeZoneInfo.ConvertTimeFromUtc(
                DateTime.UtcNow,
                TimeZoneInfo.FindSystemTimeZoneById("India Standard Time"));

            admission.AdmissionDate = indiaTime;
            admission.PredictedDischargeDate = indiaTime.AddDays(3);

            await _resilientService.AdmitPatientAsync(admission);

            // Log Event
            await _audit.LogAsync("ADMISSION", $"Admission created for {admission.Patient.Name}", "Admission", admission.Id);
            await _logService.LogEventAsync(admission.Patient.Id, admission.Patient.Name, "Admitted", $"Allocated to Unit {bed.BedNumber}. Priority: {priority}");

            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);

            TempData["Success"] = $"Patient allocated to bed {bed.BedNumber}.";
            return RedirectToReferer();
        }

        // ===================== WAITLIST =====================
        private async Task AddToWaitlist(Patient patient, int? preferredBedId, PriorityLevel priorityRequest = PriorityLevel.Stable)
        {
            // Override strict keyword check if priority is manually critical
            PriorityLevel priority = priorityRequest;

            // Fallback: Check 'Critical' keyword in condition only if manual is Stable (default)
            if (priority == PriorityLevel.Stable && patient.MedicalCondition?.ToLower().Contains("critical") == true)
            {
                priority = PriorityLevel.Critical;
            }

            var entry = new WaitingListEntry
            {
                PatientName = patient.Name,
                Age = patient.Age,
                Gender = patient.Gender,
                MedicalCondition = patient.MedicalCondition,
                Priority = priority, // Auto-sets PriorityScore via getter
                PreferredBedId = preferredBedId,
                AddedDate = DateTime.UtcNow
            };

            Console.WriteLine($"[DEBUG] Adding to Waitlist: Name='{entry.PatientName}', Priority={entry.Priority}");

            _context.WaitingList.Add(entry);
            await _context.SaveChangesAsync();

            // Notify Staff
            string msg = $"Patient {patient.Name} added to waitlist.";
            string type = "info";
            if(priority == PriorityLevel.Critical) 
            {
                msg = $"CRITICAL patient {patient.Name} added to waitlist!";
                type = "error"; // Red toast
            }

             await _hubContext.Clients.All.SendAsync("ReceiveNotification", msg, type);
        }

        // ===================== DISCHARGE =====================
        [HttpPost]
        public async Task<IActionResult> Discharge(int id)
        {
            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (admission == null)
                return NotFound();

            var success = await _resilientService.DischargePatientAsync(id);
            if (!success)
            {
                TempData["Error"] = "Discharge failed.";
                return RedirectToReferer();
            }

            admission.Bed.Status = BedStatus.Cleaning;
            admission.Bed.LastStatusUpdate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Log Event
            await _audit.LogAsync("DISCHARGE", $"Patient {admission.Patient.Name} discharged", "Admission", id);
            await _logService.LogEventAsync(admission.Patient.Id, admission.Patient.Name, "Discharged", "Patient discharged home.");

            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", admission.Bed);
            await _hubContext.Clients.All.SendAsync(
                "ReceiveNotification",
                $"Patient {admission.Patient.Name} discharged. Bed is under cleaning.",
                "info");

            await _hubContext.Clients.All.SendAsync("ReceiveAdmissionRemove", id);

            // 🚀 Start auto-clean + allocation pipeline
            _ = HandleCleaningAndAutoAllocateAsync(admission.BedId);

            TempData["Success"] = "Patient discharged. Cleaning started.";
            return RedirectToReferer();
        }

        // ===================== CLEANING + AUTO / MANUAL ALLOCATION =====================
        private async Task HandleCleaningAndAutoAllocateAsync(int bedId)
        {
            using var scope = _scopeFactory.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
            var hub = scope.ServiceProvider.GetRequiredService<IHubContext<BedHub>>();

            // ⏱ Auto-clean delay
            await Task.Delay(TimeSpan.FromSeconds(30));

            var bed = await context.Beds.FindAsync(bedId);
            if (bed == null)
                return;

            // ✅ Ensure AVAILABLE
            if (bed.Status == BedStatus.Cleaning)
            {
                bed.Status = BedStatus.Available;
                bed.LastStatusUpdate = DateTime.UtcNow;
                await context.SaveChangesAsync();

                await hub.Clients.All.SendAsync("ReceiveBedUpdate", bed);

                // ✅ CLEANING COMPLETED NOTIFICATION
                await hub.Clients.All.SendAsync(
                    "ReceiveNotification",
                    $"Bed {bed.BedNumber} cleaning completed. Bed is now available.",
                    "success"
                );
            }

            // 🚀 Allocate waiting list (ALWAYS)
            await AllocateFromWaitingListScopedAsync(context, hub, bedId);
        }

        private async Task AllocateFromWaitingListScopedAsync(
            HospitalDbContext context,
            IHubContext<BedHub> hub,
            int freedBedId)
        {
            // ✅ Respect PreferredBedId
            var candidate = await context.WaitingList
                .Where(w => w.PreferredBedId == null || w.PreferredBedId == freedBedId)
                .OrderByDescending(w => w.Priority)
                .ThenBy(w => w.AddedDate)
                .FirstOrDefaultAsync();

            if (candidate == null)
                return;

            var bed = await context.Beds.FindAsync(freedBedId);
            if (bed == null || bed.Status != BedStatus.Available)
                return;

            var patient = await context.Patients
                .FirstOrDefaultAsync(p => p.Name == candidate.PatientName);

            if (patient == null)
            {
                patient = new Patient
                {
                    Name = candidate.PatientName,
                    Age = candidate.Age,
                    Gender = candidate.Gender,
                    MedicalCondition = candidate.MedicalCondition
                };
                context.Patients.Add(patient);
                await context.SaveChangesAsync();
            }

            var admission = new Admission
            {
                PatientId = patient.Id,
                BedId = bed.Id,
                AdmissionDate = DateTime.UtcNow,
                PredictedDischargeDate = DateTime.UtcNow.AddDays(3)
            };

            bed.Status = BedStatus.Occupied;
            bed.LastStatusUpdate = DateTime.UtcNow;

            context.Admissions.Add(admission);
            context.WaitingList.Remove(candidate);
            await context.SaveChangesAsync();

            await hub.Clients.All.SendAsync("ReceiveAdmissionAdd", admission);
            await hub.Clients.All.SendAsync("ReceiveBedUpdate", bed);
            // ✅ WAITLIST ALLOCATION NOTIFICATION
            await hub.Clients.All.SendAsync(
                "ReceiveNotification",
                $"Waiting list patient {candidate.PatientName} allocated to bed {bed.BedNumber}.",
                "success");
        }

        // ===================== MANUAL AUTHORISE =====================
        [HttpPost]
        public async Task<IActionResult> CompleteCleaning(int bedId)
        {
            var bed = await _context.Beds.FindAsync(bedId);
            if (bed == null)
            {
                TempData["Popup"] = "Bed not found.";
                return RedirectToReferer();
            }

            bed.Status = BedStatus.Available;
            bed.LastStatusUpdate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);

            // ✅ Notify cleaning completion
            await _hubContext.Clients.All.SendAsync(
                "ReceiveNotification",
                $"Bed {bed.BedNumber} authorized for immediate use.",
                "success"
            );

            // ✅ IMMEDIATE allocation (NO delay)
            await AllocateFromWaitingListScopedAsync(_context, _hubContext, bedId);

            TempData["Notification"] =
                $"Bed {bed.BedNumber} authorized and allocation processed.";

            return RedirectToReferer();
        }
        // ===================== PROMOTE =====================
        [HttpPost]
        public async Task<IActionResult> Promote(int id, int bedId)
        {
            // 1️⃣ Get waiting list entry
            var entry = await _context.WaitingList.FindAsync(id);
            if (entry == null)
            {
                TempData["Popup"] = "Waiting list entry not found.";
                return RedirectToReferer();
            }

            // 2️⃣ Get bed
            var bed = await _context.Beds.FindAsync(bedId);
            if (bed == null)
            {
                TempData["Popup"] = "Selected bed not found.";
                return RedirectToReferer();
            }

            // 3️⃣ Emergency rule → cannot allocate if not available
            if (bed.Ward == WardType.Emergency && bed.Status != BedStatus.Available)
            {
                TempData["Popup"] =
                    "Emergency bed is currently unavailable. Patient cannot be allocated.";
                return RedirectToReferer();
            }

            // 4️⃣ If bed not available → update preference only
            if (bed.Status != BedStatus.Available)
            {
                entry.PreferredBedId = bedId;
                await _context.SaveChangesAsync();

                TempData["Notification"] =
                    $"Waiting list updated. Patient will be allocated to bed {bed.BedNumber} when available.";
                return RedirectToReferer();
            }

            // 5️⃣ Get or create patient (🔥 FIX FOR FK ERROR 🔥)
            var patient = await _context.Patients
                .FirstOrDefaultAsync(p => p.Name == entry.PatientName);

            if (patient == null)
            {
                patient = new Patient
                {
                    Name = entry.PatientName,
                    Age = entry.Age,
                    Gender = entry.Gender,
                    MedicalCondition = entry.MedicalCondition
                };

                _context.Patients.Add(patient);
                await _context.SaveChangesAsync(); // ✅ REQUIRED so Patient.Id exists
            }

            // 6️⃣ Create admission using VALID PatientId
            var admission = new Admission
            {
                PatientId = patient.Id,              // ✅ FK SAFE
                BedId = bed.Id,
                AdmissionDate = DateTime.UtcNow,
                PredictedDischargeDate = DateTime.UtcNow.AddDays(3)
            };

            // 7️⃣ Update bed
            bed.Status = BedStatus.Occupied;
            bed.LastStatusUpdate = DateTime.UtcNow;

            // 8️⃣ Persist
            _context.Admissions.Add(admission);
            _context.WaitingList.Remove(entry);
            await _context.SaveChangesAsync();

            // Log Event
            await _logService.LogEventAsync(patient.Id, patient.Name, "Waitlist Promotion", $"Allocated to Unit {bed.BedNumber} from waitlist.");

            // 9️⃣ SignalR updates
            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
            await _hubContext.Clients.All.SendAsync("ReceiveAdmissionAdd", admission);
            await _hubContext.Clients.All.SendAsync(
                "ReceiveNotification",
                $"Patient {patient.Name} allocated to bed {bed.BedNumber}.",
                "success"
            );

            TempData["Success"] =
                $"Patient {patient.Name} successfully allocated to bed {bed.BedNumber}.";

            return RedirectToReferer();
        }

        // ===================== MAINTENANCE =====================
        [HttpPost]
        public async Task<IActionResult> ToggleMaintenance([FromForm] int bedId, [FromForm] string reason)
        {
            try 
            {
                var bed = await _context.Beds.FindAsync(bedId);
                if (bed == null) return Json(new { success = false, message = "Bed not found" });

                if (bed.Status == BedStatus.Occupied)
                    return Json(new { success = false, message = "Cannot maintain an occupied bed." });

                string message = "";
                string type = "info";

                if (bed.Status == BedStatus.Maintenance)
                {
                    // ✅ End Maintenance -> Available
                    bed.Status = BedStatus.Available;
                    message = $"Bed {bed.BedNumber} maintenance completed. Now available.";
                    type = "success";
                    
                    // Trigger allocation check SAFELY using a new scope (Fire-and-forget)
                    int safeBedId = bed.Id;
                    _ = Task.Run(async () =>
                    {
                        using var scope = _scopeFactory.CreateScope();
                        var scopedContext = scope.ServiceProvider.GetRequiredService<HospitalDbContext>();
                        var scopedHub = scope.ServiceProvider.GetRequiredService<IHubContext<BedHub>>();
                        await AllocateFromWaitingListScopedAsync(scopedContext, scopedHub, safeBedId);
                    });
                }
                else
                {
                    // Start Maintenance
                    bed.Status = BedStatus.Maintenance;
                    message = $"Bed {bed.BedNumber} marked for maintenance: {reason ?? "Unspecified"}";
                    type = "warning";
                    await _audit.LogAsync("MAINTENANCE_START", message, "Bed", bedId);
                }

                bed.LastStatusUpdate = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
                await _hubContext.Clients.All.SendAsync("ReceiveNotification", message, type);

                return Json(new { success = true, message = message });
            } 
            catch(Exception ex) 
            {
                return Json(new { success = false, message = "Maintenance toggle failed: " + ex.Message });
            }
        }
        // ===================== UPDATE =====================
        [HttpPost]
        public async Task<IActionResult> Update(int id, DateTime? predictedDischargeDate, int? bedId)
        {
            var admission = await _context.Admissions.FindAsync(id);
            if (admission == null)
                return Json(new { success = false, message = "Admission not found." });

            if (predictedDischargeDate.HasValue &&
                predictedDischargeDate.Value.Date < DateTime.UtcNow.Date)
            {
                return Json(new
                {
                    success = false,
                    message = "Past dates are not allowed."
                });
            }

            try
            {
                // Capture previous bed and patient info for history/logging
                var previousBedId = admission.BedId;
                var previousBed = await _context.Beds.FindAsync(previousBedId);
                var previousBedNumber = previousBed?.BedNumber ?? "Unknown";

                var patient = await _context.Patients.FindAsync(admission.PatientId);
                var patientName = patient?.Name ?? "Unknown";

                // Use the service to handle complex logic (bed moves, etc)
                // If bedId is null or same, it just updates date
                var success = await _resilientService.UpdateAdmissionAsync(id, predictedDischargeDate ?? admission.PredictedDischargeDate, bedId);

                if (!success) return Json(new { success = false, message = "Update failed or discharged." });

                // Refresh context to get updated admission with Bed & Patient
                var updatedAdm = await _context.Admissions
                    .Include(a => a.Bed)
                    .Include(a => a.Patient)
                    .FirstOrDefaultAsync(a => a.Id == id);

                // If bed changed, write a patient log and notify clients with consistent bed numbers
                if (updatedAdm != null && updatedAdm.BedId != previousBedId)
                {
                    var newBedNumber = updatedAdm.Bed?.BedNumber ?? "Unknown";

                    // Log transfer/change for history
                    await _logService.LogEventAsync(
                        updatedAdm.PatientId,
                        updatedAdm.Patient?.Name ?? patientName,
                        "Transfer",
                        $"Transferred from {previousBedNumber} to {newBedNumber}"
                    );

                    // Update both bed visuals (old and new) so UI and history remain consistent
                    var prevBedUpdated = await _context.Beds.FindAsync(previousBedId);
                    if (prevBedUpdated != null)
                        await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", prevBedUpdated);

                    if (updatedAdm.Bed != null)
                        await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", updatedAdm.Bed);

                    // Notify staff
                    await _hubContext.Clients.All.SendAsync(
                        "ReceiveNotification",
                        $"Patient {updatedAdm.Patient?.Name ?? patientName} moved from {previousBedNumber} to {newBedNumber}",
                        "success"
                    );
                }
                else
                {
                    // If bed didn't change, still publish updated bed (if any) to keep UI in sync
                    if (updatedAdm?.Bed != null)
                    {
                         await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", updatedAdm.Bed);
                    }
                }

                return Json(new { success = true, message = "Admission updated successfully." });
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        // ===================== TRANSFER =====================
        [HttpPost]
        public async Task<IActionResult> Transfer(int patientId, int targetBedId)
        {
            // 1. Validate Target Bed
            var targetBed = await _context.Beds.FindAsync(targetBedId);
            if (targetBed == null || targetBed.Status != BedStatus.Available)
                return Json(new { success = false, message = "Target bed is not available." });

            // 2. Get Active Admission
            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.PatientId == patientId && a.ActualDischargeDate == null);

            if (admission == null)
                return Json(new { success = false, message = "Active admission not found." });

            var oldBed = admission.Bed;
            
            // 3. Logic: Update Admission
            admission.BedId = targetBedId;
            
            // 4. Update Bed Statuses
            oldBed.Status = BedStatus.Cleaning; // Old bed needs cleaning
            oldBed.LastStatusUpdate = DateTime.UtcNow;

            targetBed.Status = BedStatus.Occupied;
            targetBed.LastStatusUpdate = DateTime.UtcNow;

            // 5. Log & Notify
            await _logService.LogEventAsync(patientId, admission.Patient.Name, "Transfer", $"Transferred from {oldBed.BedNumber} to {targetBed.BedNumber}");
            
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", oldBed);
            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", targetBed);
             await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Patient {admission.Patient.Name} moved to Bed {targetBed.BedNumber}", "success");

             // 🚀 Start auto-clean on old bed 
            _ = HandleCleaningAndAutoAllocateAsync(oldBed.Id);

            return Json(new { success = true, message = "Transfer successful." });
        }

        // ===================== HELPERS =====================
        // ===================== LOGGING =====================
        private async Task LogEvent(int patientId, string name, string evt, string details)
        {
            await _audit.LogAsync(evt.ToUpper(), $"{name}: {details}", "Patient", patientId);
        }

        [HttpGet("GetLogs")]
        [Produces("application/json")]
        public async Task<IActionResult> GetLogs(int patientId)
        {
            try 
            {
                // Check if table exists (quick safeguard)
                // In production, we assume it exists. Here we catch if it doesn't.
                var logs = await _context.PatientLogs
                    .Where(l => l.PatientId == patientId)
                    .OrderByDescending(l => l.Timestamp)
                    .ToListAsync();
                
                return Ok(logs); 
            }
            catch (Exception ex)
            {
                // Return empty list instead of error so UI doesn't break
                Console.WriteLine("Log Error: " + ex.Message);
                return Ok(new List<object>()); 
            }
        }

        // ===================== DOCUMENTATION =====================
        [HttpGet]
        public async Task<IActionResult> DischargeSummary(int id)
        {
            var admission = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (admission == null)
            {
                // Try to find in archives if not active
                var archive = await _context.DischargedPatients.FirstOrDefaultAsync(d => d.AdmissionId == id);
                if (archive != null)
                {
                    // Reconstruct a temporary Admission object for the view
                    admission = new Admission
                    {
                        Id = id,
                        Patient = new Patient { Name = archive.PatientName, Age = archive.Age, Gender = archive.Gender, MedicalCondition = archive.MedicalCondition }, // Using Reason as Condition
                        Bed = new Bed { BedNumber = archive.BedNumber },
                        AdmissionDate = archive.AdmissionDate,
                        ActualDischargeDate = archive.DischargeDate,
                        AssignedDoctor = "Dr. Assigned (Archived)",
                        AssignedNurse = "Staff Nurse"
                    };

                    // Name Recovery from ID if "Unknown"
                    if ((admission.Patient.Name == "Unknown" || string.IsNullOrEmpty(admission.Patient.Name)) && archive.PatientId.HasValue)
                    {
                         var realPatient = await _context.Patients.FindAsync(archive.PatientId.Value);
                         if(realPatient != null) admission.Patient.Name = realPatient.Name;
                    }
                }
                else
                {
                    // Fallback: If not in archive, try to find patient by ID if possible (though ID param is AdmissionID)
                    // If we can't find it, we must 404
                    return NotFound();
                }
            }
            
            // Ensure Patient Name is not null if we found an active admission but somehow patient is missing
            if (admission.Patient == null && admission.PatientId > 0)
            {
                 admission.Patient = await _context.Patients.FindAsync(admission.PatientId);
            }

            return View(admission);
        }

        // ===================== WAITLIST MANAGEMENT =====================
        [HttpPost]
        public async Task<IActionResult> RemoveFromWaitlist(int id)
        {
            var entry = await _context.WaitingList.FindAsync(id);
            if (entry == null)
            {
                TempData["Popup"] = "Entry not found.";
                return RedirectToReferer();
            }

            _context.WaitingList.Remove(entry);
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Patient {entry.PatientName} removed from waiting list.", "info");
            
            TempData["Notification"] = "Patient removed from waiting list.";
            return RedirectToReferer();
        }

        private IActionResult RedirectToReferer()
        {
            var referer = Request.Headers["Referer"].ToString();
            return string.IsNullOrEmpty(referer)
                ? RedirectToAction("Index", "Home")
                : Redirect(referer);
        }
    }
}