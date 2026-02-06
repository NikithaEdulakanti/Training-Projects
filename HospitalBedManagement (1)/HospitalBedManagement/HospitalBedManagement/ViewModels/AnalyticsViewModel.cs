using System.Collections.Generic;

namespace HospitalBedManagement.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalBeds { get; set; }
        public int OccupiedBeds { get; set; }
        public int AvailableBeds { get; set; }
        public double OccupancyRate { get; set; }

        // Charts Data
        public List<string> WardLabels { get; set; } = new List<string>();
        public List<int> WardOccupancyData { get; set; } = new List<int>();
        
        public List<string> TrendLabels { get; set; } = new List<string>();
        public List<int> AdmissionsTrendData { get; set; } = new List<int>();
        public List<int> DischargesTrendData { get; set; } = new List<int>();
    }
}
