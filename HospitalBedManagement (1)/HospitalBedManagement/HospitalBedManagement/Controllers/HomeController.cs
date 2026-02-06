using Microsoft.AspNetCore.Mvc;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using HospitalBedManagement.ViewModels;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using HospitalBedManagement.Services;

namespace HospitalBedManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class HomeController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly AnalyticsService _analytics;

        public HomeController(HospitalDbContext context, AnalyticsService analytics)
        {
            _context = context;
            _analytics = analytics;
        }

        public async Task<IActionResult> Index()
        {
            var beds = await _context.Beds.ToListAsync();
            var activeAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => !a.IsDischarged)
                .ToListAsync();

            //var dischargedAdmissions = await _context.Admissions
            //    .Include(a => a.Patient)
            //    .Include(a => a.Bed)
            //    .Where(a => a.IsDischarged)
            //    .OrderByDescending(a => a.ActualDischargeDate)
            //    .Take(50)
            //    .ToListAsync();

            var dischargedAdmissions = await _context.Admissions
    .Include(a => a.Patient)   // 🔥 REQUIRED
    .Include(a => a.Bed)       // 🔥 REQUIRED
    .Where(a => a.ActualDischargeDate != null)
    .OrderByDescending(a => a.ActualDischargeDate)
    .ToListAsync();

            var waitingList = await _context.WaitingList
                .OrderByDescending(w => w.Priority)
                .ThenBy(w => w.AddedDate)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                Beds = beds,
                ActiveAdmissions = activeAdmissions,
                DischargedAdmissions = dischargedAdmissions,
                WaitingList = waitingList,
                WardPredictions = await _analytics.GetWardPredictionsAsync()
            };

            return View(viewModel);
        }

        public async Task<IActionResult> LiveBeds(string status = null)
        {
            var query = _context.Beds.AsQueryable();

            if (!string.IsNullOrEmpty(status))
            {
                if (status.Equals("Service", StringComparison.OrdinalIgnoreCase))
                {
                    query = query.Where(b => b.Status == BedStatus.Cleaning || b.Status == BedStatus.Maintenance);
                    ViewData["FilterTitle"] = "(Cleaning & Maintenance Only)";
                }
                else if (Enum.TryParse<BedStatus>(status, true, out var statusEnum))
                {
                    query = query.Where(b => b.Status == statusEnum);
                    ViewData["FilterTitle"] = $"({status} Only)";
                }
            }

            var beds = await query.ToListAsync();

            // We still need admissions for bed details modal
            var activeAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Where(a => !a.IsDischarged)
                .ToListAsync();

            return View(new DashboardViewModel { Beds = beds, ActiveAdmissions = activeAdmissions });
        }

        public async Task<IActionResult> Patients()
        {
            var activeAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => !a.IsDischarged)
                .OrderByDescending(a => a.AdmissionDate)
                .ToListAsync();

            var beds = await _context.Beds.ToListAsync();

            return View(new DashboardViewModel { ActiveAdmissions = activeAdmissions, Beds = beds });
        }

        public async Task<IActionResult> Registration(int? bedId)
        {
            var beds = await _context.Beds.ToListAsync();
            ViewData["BedsJson"] = System.Text.Json.JsonSerializer.Serialize(beds);

            // Get Patients ready for Admission (Reviewed by Doctor)
            var reviewedPatients = await _context.Patients
                .Where(p => p.Status == PatientStatus.Reviewed)
                .OrderByDescending(p => p.Id)
                .Select(p => new { 
                    id = p.Id, 
                    name = p.Name, 
                    firstName = p.FirstName,
                    lastName = p.LastName,
                    age = p.Age, 
                    gender = p.Gender, 
                    medicalCondition = p.MedicalCondition, 
                    officialId = p.OfficialId,
                    bloodGroup = p.BloodGroup,
                    guardianName = p.GuardianName,
                    address = p.Address 
                })
                .ToListAsync();

            // Fetch Staff for Dropdowns
            ViewBag.Doctors = await _context.Staff
                .Where(s => s.Role == StaffRole.Doctor)
                .Select(s => new { s.Id, s.Name, s.Specialty })
                .ToListAsync();

            ViewBag.Nurses = await _context.Staff
                .Where(s => s.Role == StaffRole.Nurse)
                .Select(s => new { s.Id, s.Name })
                .ToListAsync();

            ViewBag.ReviewedPatients = reviewedPatients;
            ViewBag.SelectedBedId = bedId ?? 0;

            return View(new AdmissionViewModel());
        }

        public async Task<IActionResult> Waitlist()
        {
            var waitingList = await _context.WaitingList
                .OrderByDescending(w => w.Priority)
                .ThenBy(w => w.AddedDate)
                .ToListAsync();

            var beds = await _context.Beds.ToListAsync(); // Needed for promotion modal

            return View(new DashboardViewModel { WaitingList = waitingList, Beds = beds });
        }

        public async Task<IActionResult> Archive()
        {
            // 1. Fetch persistent archive (Legacy + New)
            var archives = await _context.DischargedPatients
                .OrderByDescending(d => d.DischargeDate)
                .ToListAsync();

            // 2. Fetch linked admissions to get PatientID for timeline
            var admIds = archives.Select(x => x.AdmissionId).Where(id => id.HasValue).Cast<int>().ToList();
            var admissionContext = await _context.Admissions
                .Where(a => admIds.Contains(a.Id))
                .Select(a => new { a.Id, a.PatientId, a.Bed }) // Projection
                .ToDictionaryAsync(k => k.Id);

            // 3. Map to Admission View Model
            var displayList = new List<Admission>();

            foreach (var item in archives)
            {
                var patientId = 0;
                string bedNum = item.BedNumber;

                // Enrich with PatientId from operational table if still exists
                if (item.AdmissionId.HasValue && admissionContext.TryGetValue(item.AdmissionId.Value, out var linked))
                {
                    patientId = linked.PatientId;
                    // If BedNumber in archive is generic, maybe use linked bed? 
                    // But archive BedNumber is snapshot, so keep it.
                }

                displayList.Add(new Admission
                {
                    Id = item.AdmissionId ?? 0,
                    // Mock the Patient object for the View
                    Patient = new Patient 
                    { 
                        Name = item.PatientName, 
                        Id = patientId // Vital for Timeline link
                    },
                    // Mock Bed
                    Bed = new Bed { BedNumber = bedNum },
                    AdmissionDate = item.AdmissionDate,
                    ActualDischargeDate = item.DischargeDate
                });
            }

            var beds = await _context.Beds.ToListAsync();
            
            // Re-using DischargedAdmissions list in ViewModel
            return View(new DashboardViewModel { DischargedAdmissions = displayList, Beds = beds });
        }
        public async Task<IActionResult> FloorMap()
        {
            var beds = await _context.Beds.ToListAsync();
            // Need admissions for details
            var activeAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Where(a => !a.IsDischarged)
                .ToListAsync();

            return View(new DashboardViewModel { Beds = beds, ActiveAdmissions = activeAdmissions });
        }
        public async Task<IActionResult> PatientDetails(int id)
        {
            var patient = await _context.Patients
                .Include(p => p.Admissions)
                .ThenInclude(a => a.Bed)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (patient == null) return NotFound();

            return View(patient);
        }
        public async Task<IActionResult> DebugPatients()
        {
            var patients = await _context.Patients
                .Where(p => p.Status == PatientStatus.Reviewed)
                .OrderByDescending(p => p.Id)
                .Select(p => new { 
                    id = p.Id, 
                    name = p.Name, 
                    age = p.Age, 
                    gender = p.Gender, 
                    medicalCondition = p.MedicalCondition, 
                    officialId = p.OfficialId 
                })
                .ToListAsync();
            return Json(patients);
        }
    }
}
