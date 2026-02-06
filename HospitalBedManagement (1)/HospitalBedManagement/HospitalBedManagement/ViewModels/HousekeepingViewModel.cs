using System;
using System.Collections.Generic;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.ViewModels
{
    public class HousekeepingViewModel
    {
        public List<Bed> PendingBeds { get; set; } = new List<Bed>();
        public List<Bed> InProgressBeds { get; set; } = new List<Bed>();
        public List<Bed> MaintenanceBeds { get; set; } = new List<Bed>();
        
        // Stats
        public int TotalDirty => PendingBeds.Count + InProgressBeds.Count;
        public int AverageTurnaroundMinutes { get; set; } = 45; // Mock data for demo
    }
}
