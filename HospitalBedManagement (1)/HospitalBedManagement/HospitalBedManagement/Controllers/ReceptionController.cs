using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace HospitalBedManagement.Controllers
{
    [Authorize(Roles = "Reception")]
    public class ReceptionController : Controller
    {
        private readonly HospitalDbContext _context;

        public ReceptionController(HospitalDbContext context)
        {
            _context = context;
        }

        // Dashboard: List of Registered Patients awaiting Triage
        public async Task<IActionResult> Index()
        {
            var patients = await _context.Patients
                .Where(p => p.Status == PatientStatus.Registered)
                .OrderByDescending(p => p.Id)
                .ToListAsync();

            return View(patients);
        }

        // GET: Register Form
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        // POST: Register Patient
        [HttpPost]
        public async Task<IActionResult> Register(Patient patient)
        {
            // Manual validation since some fields are nullable logic-wise
            if (string.IsNullOrWhiteSpace(patient.FirstName) || string.IsNullOrWhiteSpace(patient.LastName))
            {
                ModelState.AddModelError("Name", "First and Last Name are required.");
                return View(patient);
            }

            // Defaults
            patient.Status = PatientStatus.Registered;
            patient.MedicalCondition = "Pending Review"; // Fallback for NotNull constraint if distinct from schema
            patient.OfficialId = "PID-" + DateTime.Now.ToString("yyyyMM") + "-" + new Random().Next(1000, 9999);

            _context.Patients.Add(patient);
            await _context.SaveChangesAsync();

            TempData["Success"] = $"Patient {patient.FirstName} {patient.LastName} registered successfully. ID: {patient.OfficialId}";
            return RedirectToAction("Index");
        }
    }
}
