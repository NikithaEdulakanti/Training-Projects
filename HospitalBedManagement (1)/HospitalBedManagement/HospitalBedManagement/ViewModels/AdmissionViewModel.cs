using System.ComponentModel.DataAnnotations;

namespace HospitalBedManagement.ViewModels
{
    public class AdmissionViewModel
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        // Kept for legacy binding if needed, but UI will use split fields
        public string? PatientName { get; set; }

        [Required]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; } = string.Empty;

        [Required]
        public string MedicalCondition { get; set; } = string.Empty;

        [Required]
        public int BedId { get; set; }

        public string? BloodGroup { get; set; }
        public string? GuardianName { get; set; }
        public string? Address { get; set; }

        public bool IsEmergency { get; set; }

        public string? AssignedDoctor { get; set; }
        public string? AssignedNurse { get; set; }

        // New FK Binding
        public int? DoctorId { get; set; }
        public int? NurseId { get; set; }

        /// <summary>
        /// Triage priority: 0 = Stable, 1 = Serious, 2 = Critical
        /// </summary>
        /// <summary>
        /// Triage priority: 0 = Stable, 1 = Serious, 2 = Critical
        /// </summary>
        public int TriagePriority { get; set; }

        public int? ExistingPatientId { get; set; }
    }
}
