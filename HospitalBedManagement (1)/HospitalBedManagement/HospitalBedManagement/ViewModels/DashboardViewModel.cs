using System.Collections.Generic;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.ViewModels
{
    public class DashboardViewModel
    {
        public List<Bed> Beds { get; set; } = new();
        public List<Admission> ActiveAdmissions { get; set; } = new();
        public List<Admission> DischargedAdmissions { get; set; } = new();
        public List<WaitingListEntry> WaitingList { get; set; } = new();
        public List<DischargedPatient> DischargedParam { get; set; } = new();
        
        // Stats
        public int TotalBeds => Beds.Count;
        public int AvailableBeds => Beds.Count(b => b.Status == BedStatus.Available);
        public int OccupiedBeds => Beds.Count(b => b.Status == BedStatus.Occupied);
        public int IcuAvailable => Beds.Count(b => b.Ward == WardType.ICU && b.Status == BedStatus.Available);

        public Dictionary<string, string> WardPredictions { get; set; } = new();
    }
}
