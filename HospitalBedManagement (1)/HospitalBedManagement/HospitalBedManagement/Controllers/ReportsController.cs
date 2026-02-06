using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using HospitalBedManagement.Services;

namespace HospitalBedManagement.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ReportsController : Controller
    {
        private readonly HospitalDbContext _context;
        private readonly AnalyticsService _analytics;

        public ReportsController(HospitalDbContext context, AnalyticsService analytics)
        {
            _context = context;
            _analytics = analytics;
        }

        [HttpGet]
        public async Task<IActionResult> GetBedPredictions()
        {
            var predictions = await _analytics.GetWardPredictionsAsync();
            return Json(predictions);
        }

        public async Task<IActionResult> Index()
        {
            // 1. Bed Occupancy Stats
            var beds = await _context.Beds.ToListAsync();
            var totalBeds = beds.Count;
            var occupiedBeds = beds.Count(b => b.Status == BedStatus.Occupied);
            var availableBeds = beds.Count(b => b.Status == BedStatus.Available);
            var occupancyRate = totalBeds > 0 ? (double)occupiedBeds / totalBeds * 100 : 0;

            // 2. Ward Distribution
            var wardStats = beds.GroupBy(b => b.Ward)
                .Select(g => new { Ward = g.Key.ToString(), Count = g.Count(b => b.Status == BedStatus.Occupied) })
                .ToDictionary(k => k.Ward, v => v.Count);

            // 3. Admission Trends (Last 7 Days)
            var last7Days = DateTime.UtcNow.AddDays(-6).Date;
            var admissions = await _context.Admissions
                .Where(a => a.AdmissionDate >= last7Days)
                .ToListAsync();

            var trendData = new List<int>();
            var labels = new List<string>();

            for (int i = 0; i < 7; i++)
            {
                var date = last7Days.AddDays(i);
                labels.Add(date.ToString("MMM dd"));
                trendData.Add(admissions.Count(a => a.AdmissionDate.Date == date));
            }

            var viewModel = new ViewModels.AnalyticsViewModel
            {
                TotalBeds = totalBeds,
                OccupiedBeds = occupiedBeds,
                AvailableBeds = availableBeds,
                OccupancyRate = Math.Round(occupancyRate, 1),
                WardLabels = wardStats.Keys.ToList(),
                WardOccupancyData = wardStats.Values.ToList(),
                TrendLabels = labels,
                AdmissionsTrendData = trendData
            };

            // 4. Real Stats: Average Length of Stay (ALOS)
            var dischargedAdmissions = await _context.Admissions
                .Where(a => a.ActualDischargeDate != null)
                .ToListAsync();

            double avgStayDays = 0;
            if (dischargedAdmissions.Any())
            {
                avgStayDays = dischargedAdmissions.Average(a => (a.ActualDischargeDate.Value - a.AdmissionDate).TotalDays);
            }

            // 5. Real Stats: Admissions Today
            var admittedToday = await _context.Admissions
                .CountAsync(a => a.AdmissionDate >= DateTime.UtcNow.Date);

            ViewData["TotalAdmissions"] = await _context.Admissions.CountAsync(); // Lifetime
            ViewData["AvgTurnaroundTime"] = avgStayDays > 0 ? $"{avgStayDays:0.0} days" : "N/A"; // Re-purposing the card for Avg Stay
            ViewData["StaffEfficiencyScore"] = admittedToday.ToString(); // Re-purposing for "Admissions Today"

            return View(viewModel);
        }
    }
}
