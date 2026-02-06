using System;

namespace HospitalBedManagement.Models
{
    public class AuditLog
    {
        public int Id { get; set; }
        public string Action { get; set; }        // e.g., "ADMISSION", "DISCHARGE", "MAINTENANCE"
        public string Details { get; set; }       // e.g., "Patient John Doe assigned to Bed 101"
        public string PerformedBy { get; set; }   // e.g., "admin" (Username)
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        // Optional links
        public string EntityType { get; set; }    // "Patient", "Bed"
        public int? EntityId { get; set; }
    }
}
