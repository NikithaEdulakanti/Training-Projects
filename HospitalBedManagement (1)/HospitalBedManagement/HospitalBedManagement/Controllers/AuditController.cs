using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace HospitalBedManagement.Controllers
{
    [Authorize(Roles = "Admin")] // Only Admins can see audit logs
    public class AuditController : Controller
    {
        private readonly HospitalDbContext _context;

        public AuditController(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var logs = await _context.AuditLogs
                .OrderByDescending(l => l.Timestamp)
                .Take(100)
                .ToListAsync();
            return View(logs);
        }
    }
}
