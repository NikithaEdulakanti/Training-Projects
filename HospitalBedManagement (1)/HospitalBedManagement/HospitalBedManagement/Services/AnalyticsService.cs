using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace HospitalBedManagement.Services
{
    public class AnalyticsService
    {
        private readonly HospitalDbContext _context;

        public AnalyticsService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Dictionary<string, string>> GetWardPredictionsAsync()
        {
            var result = new Dictionary<string, string>();
            var wards = Enum.GetValues(typeof(WardType)).Cast<WardType>();

            foreach (var ward in wards)
            {
                var wardName = ward.ToString();
                
                // 1. Check for available beds
                var hasAvailable = await _context.Beds
                    .AnyAsync(b => b.Ward == ward && b.Status == BedStatus.Available);

                if (hasAvailable)
                {
                    result[wardName] = "Available Now";
                    continue;
                }

                // 2. If full, find earliest discharge
                var nextDischarge = await _context.Admissions
                    .Where(a => !a.IsDischarged && a.Bed.Ward == ward)
                    .OrderBy(a => a.PredictedDischargeDate)
                    .Select(a => a.PredictedDischargeDate)
                    .FirstOrDefaultAsync();

                if (nextDischarge == default)
                {
                    result[wardName] = "No active discharges planned";
                    continue;
                }

                var timeUntil = nextDischarge - DateTime.UtcNow;

                if (timeUntil.TotalMinutes <= 0)
                {
                    result[wardName] = "Overdue (Any moment)";
                }
                else if (timeUntil.TotalHours < 1)
                {
                    result[wardName] = $"~{Math.Ceiling(timeUntil.TotalMinutes)} mins";
                }
                else
                {
                    result[wardName] = $"~{Math.Round(timeUntil.TotalHours, 1)} hours";
                }
            }

            return result;
        }
    }
}
