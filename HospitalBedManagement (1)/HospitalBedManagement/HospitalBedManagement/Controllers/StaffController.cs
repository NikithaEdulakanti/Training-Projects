using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using HospitalBedManagement.ViewModels;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalBedManagement.Controllers
{
    public class StaffController : Controller
    {
        private readonly HospitalDbContext _context;

        public StaffController(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // Fetch active admissions with patient details
            var admissions = await _context.Admissions
                .Include(a => a.Patient)
                .Include(a => a.Bed)
                .Where(a => !a.IsDischarged)
                .ToListAsync();

            var viewModel = new StaffDashboardViewModel
            {
                ActiveAdmissions = admissions,
                UnassignedPatients = admissions.Where(a => string.IsNullOrEmpty(a.AssignedDoctor) || string.IsNullOrEmpty(a.AssignedNurse)).ToList()
            };

            return View(viewModel);
        }
    }
}
