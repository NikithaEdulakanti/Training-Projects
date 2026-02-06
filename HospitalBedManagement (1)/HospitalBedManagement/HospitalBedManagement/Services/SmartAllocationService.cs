using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using HospitalBedManagement.Data;
using HospitalBedManagement.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalBedManagement.Services
{
    public class SmartAllocationService
    {
        private readonly HospitalDbContext _context;

        public SmartAllocationService(HospitalDbContext context)
        {
            _context = context;
        }

        public async Task<Bed?> SuggestBedAsync(string condition)
        {
            var targetWard = DetermineWard(condition);
            
            // Find available beds in correct ward
            var beds = await _context.Beds
                .Where(b => b.Ward == targetWard && b.Status == BedStatus.Available)
                .OrderBy(b => b.BedNumber)
                .ToListAsync();

            if (beds.Any())
            {
                // Simple strategy: Pick the first available. 
                // Advanced: Could pick one with least neighbors or specific equipment.
                return beds.First();
            }

            // Fallback: If ICU/Emergency full, try General? 
            // Only if request was not strict. For now, strict.
            return null;
        }

        private WardType DetermineWard(string condition)
        {
            var c = condition.ToLower();

            // ICU: Life threatening
            if (c.Contains("critical") || c.Contains("coma") || c.Contains("heart") || c.Contains("stroke") || c.Contains("failure") || c.Contains("attack") || c.Contains("severe"))
                return WardType.ICU;

            // Emergency: Acute trauma
            if (c.Contains("trauma") || c.Contains("burn") || c.Contains("shock") || c.Contains("accident") || c.Contains("chest pain") || c.Contains("wound") || c.Contains("poison") || c.Contains("bite"))
                return WardType.Emergency;

            // Surgical: Operations
            if (c.Contains("fracture") || c.Contains("surgery") || c.Contains("appendicitis") || c.Contains("gallstones") || c.Contains("tumor") || c.Contains("hernia") || c.Contains("replacement"))
                return WardType.Surgical;

            // Default
            return WardType.General;
        }
    }
}
