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
    [Authorize(Roles = "Doctor")]
    public class DoctorController : Controller
    {
        private readonly HospitalDbContext _context;

        public DoctorController(HospitalDbContext context)
        {
            _context = context;
        }

        // Dashboard: Shows patients waiting for triage
        public async Task<IActionResult> Index()
        {
            var queue = await _context.Patients
                .Where(p => p.Status == PatientStatus.Registered)
                .OrderBy(p => p.Id)
                .ToListAsync();

            return View(queue);
        }

        // GET: Triage Form
        [HttpGet]
        public async Task<IActionResult> Triage(int id)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();
            return View(patient);
        }

        // POST: Submit Diagnosis & Request Admission
        [HttpPost]
        public async Task<IActionResult> Triage(int id, string medicalCondition, bool isCritical)
        {
            var patient = await _context.Patients.FindAsync(id);
            if (patient == null) return NotFound();

            if (string.IsNullOrWhiteSpace(medicalCondition))
            {
                ModelState.AddModelError("MedicalCondition", "Diagnosis is required.");
                return View(patient);
            }

            // Update Medical Info
            // Prepend Critical flag if checkbox checked
            patient.MedicalCondition = isCritical ? "(CRITICAL) " + medicalCondition : medicalCondition;
            
            // Move to Next Stage
            patient.Status = PatientStatus.Reviewed;

            await _context.SaveChangesAsync();

            TempData["Success"] = $"Diagnosis submitted for {patient.FirstName}. Admission Requested.";
            return RedirectToAction("Index");
        }
    }
}
