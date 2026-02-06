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
    [Authorize]
    public class HomeController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly ResilientHospitalService _service;

        public HomeController(HospitalDbContext context, ResilientHospitalService service)
        {
            _context = context;
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            await _service.SyncBedOccupancyAsync(); // Self-heal on load
            var beds = await _context.Beds.ToListAsync();
            var activeAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => !a.IsDischarged)
                .ToListAsync();

            var dischargedAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => a.IsDischarged)
                .OrderByDescending(a => a.ActualDischargeDate)
                .Take(50)
                .ToListAsync();

            var waitingList = await _context.WaitingList
                .OrderByDescending(w => w.PriorityScore)
                .ThenBy(w => w.AddedDate)
                .ToListAsync();

            var viewModel = new DashboardViewModel
            {
                Beds = beds,
                ActiveAdmissions = activeAdmissions,
                DischargedAdmissions = dischargedAdmissions,
                WaitingList = waitingList
            };

            return View(viewModel);
        }

        public async Task<IActionResult> LiveBeds()
        {
            var beds = await _context.Beds.ToListAsync();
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

        public async Task<IActionResult> Registration()
        {
            var beds = await _context.Beds.ToListAsync();
            return View(new DashboardViewModel { Beds = beds });
        }

        public async Task<IActionResult> Waitlist()
        {
            var waitingList = await _context.WaitingList
                .OrderByDescending(w => w.PriorityScore)
                .ThenBy(w => w.AddedDate)
                .ToListAsync();

            var beds = await _context.Beds.ToListAsync(); // Needed for promotion modal

            return View(new DashboardViewModel { WaitingList = waitingList, Beds = beds });
        }

        public async Task<IActionResult> Archive()
        {
            var dischargedAdmissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => a.IsDischarged)
                .OrderByDescending(a => a.ActualDischargeDate)
                .ToListAsync();

            var beds = await _context.Beds.ToListAsync();

            return View(new DashboardViewModel { DischargedAdmissions = dischargedAdmissions, Beds = beds });
        }
    }
}
