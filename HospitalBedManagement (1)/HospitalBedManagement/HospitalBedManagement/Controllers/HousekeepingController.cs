using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using HospitalBedManagement.ViewModels;
using Microsoft.AspNetCore.SignalR;
using HospitalBedManagement.Hubs;
using System.Threading.Tasks;
using System.Linq;
using System;

namespace HospitalBedManagement.Controllers
{
    [Authorize]
    public class HousekeepingController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly IHubContext<BedHub> _hubContext;

        public HousekeepingController(HospitalDbContext context, IHubContext<BedHub> hubContext)
        {
            _context = context;
            _hubContext = hubContext;
        }

        public async Task<IActionResult> Index()
        {
            var dirtyBeds = await _context.Beds
                .Where(b => b.Status == BedStatus.Cleaning || b.Status == BedStatus.Maintenance)
                .OrderByDescending(b => b.LastStatusUpdate)
                .ToListAsync();

            var viewModel = new HousekeepingViewModel
            {
                // In this simplified model, 'Cleaning' is split. 
                // We'll assume beds changed < 5 mins ago are "Pending", others "In Progress" for demo.
                PendingBeds = dirtyBeds.Where(b => b.Status == BedStatus.Cleaning && (DateTime.UtcNow - b.LastStatusUpdate).TotalMinutes < 2).ToList(),
                InProgressBeds = dirtyBeds.Where(b => b.Status == BedStatus.Cleaning && (DateTime.UtcNow - b.LastStatusUpdate).TotalMinutes >= 2).ToList(),
                MaintenanceBeds = dirtyBeds.Where(b => b.Status == BedStatus.Maintenance).ToList()
            };

            return View(viewModel);
        }

        [HttpPost]
        public async Task<IActionResult> StartCleaning(int id)
        {
            return Ok(); 
        }

        [HttpPost]
        public async Task<IActionResult> MarkClean(int id)
        {
            var bed = await _context.Beds.FindAsync(id);
            if (bed == null) return NotFound();

            // Mark Available
            bed.Status = BedStatus.Available;
            bed.LastStatusUpdate = System.DateTime.UtcNow;
            await _context.SaveChangesAsync();

            // Notify System
            await _hubContext.Clients.All.SendAsync("ReceiveBedUpdate", bed);
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", $"Bed {bed.BedNumber} cleaned and marked available.", "success");

            return RedirectToAction("Index");
        }
    }
}

