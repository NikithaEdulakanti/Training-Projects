using System;

namespace HospitalBedManagement.Models
{
    public class WaitingListEntry
    {
        public int Id { get; set; }
        // Flattened Patient Data for simplicity or Link to Patient? 
        // Creating a new Patient entity for waitlist might be complex if we reuse Patient table.
        // Let's use Embedded properties for simplicity to avoid Foreign Key issues if Patient isn't Admitted yet.
        // Actually, Patient model exists. Let's try to reuse it?
        // But Patient usually linked to Admission. 
        // Let's just store the details here, and create a real Patient entity upon Admission.
        
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public string ContactNumber { get; set; } = string.Empty;
        public string MedicalCondition { get; set; } = string.Empty;
        public DateTime AddedDate { get; set; } = DateTime.UtcNow;
        public int PriorityScore { get; set; } // For sorting critical patients
        public int? PreferredBedId { get; set; } // Specific bed requested (if any)
        public string BedLocation { get; set; } // Proposed bed location (e.g. Ward name or specific bed)
    }
}
