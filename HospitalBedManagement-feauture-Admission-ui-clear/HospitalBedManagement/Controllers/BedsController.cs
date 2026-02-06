using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using Microsoft.AspNetCore.SignalR;
using HospitalBedManagement.Hubs;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace HospitalBedManagement.Controllers
{
    [Authorize]
    public class BedsController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly IHubContext<BedHub> _hubContext;

        public BedsController(HospitalDbContext context, IHubContext<BedHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        // POST: Beds/UpdateStatus/5
        [HttpPost]
        public async Task<IActionResult> UpdateStatus(int id, BedStatus status)
        {
            var bed = await _context.Beds.FindAsync(id);
            if (bed == null) return NotFound();

            bed.Status = status;
            bed.LastStatusUpdate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
            // We can optionally broadcast stats here too, or let client calculate
            
            TempData["Success"] = "Bed status updated.";
            return RedirectToAction("Index", "Home");
        }
    }
}
