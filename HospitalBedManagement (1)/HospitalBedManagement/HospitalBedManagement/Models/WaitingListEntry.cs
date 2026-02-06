using System;

namespace HospitalBedManagement.Models
{
    public enum PriorityLevel
    {
        Stable = 0,
        Serious = 1,
        Critical = 2
    }

    public class WaitingListEntry
    {
        public int Id { get; set; }
        
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string MedicalCondition { get; set; } = string.Empty;
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;

        // New Priority Logic
        public PriorityLevel Priority { get; set; } = PriorityLevel.Stable;
        public int PriorityScore => (int)Priority * 10; // For backward compatibility / scoring

        public int? PreferredBedId { get; set; }
    }
}
