using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using System.Threading.Tasks;
using System.Linq;

namespace HospitalBedManagement.Controllers
{
    public class PatientHistoryController : Controller
    {
        private readonly HospitalDbContext _context;

        public PatientHistoryController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet("PatientHistory/{patientId}")]
        public async Task<IActionResult> Timeline(int patientId)
        {
            var patient = await _context.Patients.FindAsync(patientId);
            if (patient == null) return NotFound("Patient not found");

            var logs = await _context.PatientLogs
                .Where(l => l.PatientId == patientId)
                .OrderByDescending(l => l.Timestamp)
                .ToListAsync();

            ViewBag.PatientName = patient.Name;
            ViewBag.PatientAge = patient.Age;
            ViewBag.PatientGender = patient.Gender;
            ViewBag.MedicalCondition = patient.MedicalCondition;

            return View(logs);
        }
    }
}
