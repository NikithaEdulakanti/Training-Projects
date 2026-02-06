using System.Collections.Generic;
using HospitalBedManagement.Models;

namespace HospitalBedManagement.ViewModels
{
    public class StaffDashboardViewModel
    {
        public List<Admission> ActiveAdmissions { get; set; } = new List<Admission>();
        public List<Admission> UnassignedPatients { get; set; } = new List<Admission>(); // Kept for now if needed, but likely unused based on view changes.
    }
}
