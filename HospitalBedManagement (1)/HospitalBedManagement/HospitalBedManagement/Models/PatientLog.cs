using System;

namespace HospitalBedManagement.Models
{
    public class PatientLog
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } // De-normalized/Snapshot
        public string Event { get; set; } // "Admitted", "Discharged", "Moved"
        public string Details { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
