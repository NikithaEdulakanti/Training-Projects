using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;

namespace HospitalBedManagement.Controllers
{
    public class TestAuditController : Controller
    {
        private readonly HospitalDbContext _context;

        public TestAuditController(HospitalDbContext context)
        {
            _context = context;
        }

        [HttpGet("TestAudit/Version")]
        public string Version() => "v3";

        [HttpGet("TestAudit/CheckAnomalies")]
        public async Task<IActionResult> CheckAnomalies()
        {
            var p = await _context.Patients.Where(x => x.Name.Contains("Unknown") || x.FirstName.Contains("Unknown")).ToListAsync();
            var d = await _context.DischargedPatients.Where(x => x.PatientName.Contains("Unknown")).ToListAsync();
            var pl = await _context.PatientLogs.Where(x => x.PatientName.Contains("Unknown")).ToListAsync();
            // Check details and PerformedBy for "Unknown" (excluding "System/Unknown" which is normal)
            var a = await _context.AuditLogs
                .Where(x => (x.Details.Contains("Unknown") || x.PerformedBy.Contains("Unknown")) && x.PerformedBy != "System/Unknown")
                .ToListAsync();
            
            return Json(new { Patients = p, Discharged = d, PatientLogs = pl, AuditLogs = a });
        }
    }
}
