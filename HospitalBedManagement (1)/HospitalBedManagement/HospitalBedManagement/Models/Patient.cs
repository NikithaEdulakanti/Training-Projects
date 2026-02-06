using System.ComponentModel.DataAnnotations;

namespace HospitalBedManagement.Models
{
    public class Patient
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public int Id { get; set; }

        public string? OfficialId { get; set; } = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();

        [Required(ErrorMessage = "First Name is required.")]
        public string? FirstName { get; set; }

        [Required(ErrorMessage = "Last Name is required.")]
        public string? LastName { get; set; }

        // Computed property for backward compatibility
        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name 
        { 
            get => $"{(FirstName ?? "Unknown")} {(LastName ?? "Patient")}".Trim();
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    FirstName = "Unknown";
                    LastName = "Patient";
                    return;
                }

                var parts = value.Trim().Split(' ', 2);
                FirstName = parts[0];
                LastName = parts.Length > 1 ? parts[1] : "";
            }
        }

        [Required(ErrorMessage = "Age is required.")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
        [System.Text.Json.Serialization.JsonPropertyName("age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [System.Text.Json.Serialization.JsonPropertyName("gender")]
        public string? Gender { get; set; }

        public string? BloodGroup { get; set; } = "Unknown";
        public string? GuardianName { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        
        // Status Workflow
        public PatientStatus Status { get; set; } = PatientStatus.Registered;

        // Medical Condition is now optional at Registration phase
        [System.Text.Json.Serialization.JsonPropertyName("medicalCondition")]
        public string? MedicalCondition { get; set; } = "Pending Review";
        
        public bool IsEmergency { get; set; } = false;

        [System.Text.Json.Serialization.JsonIgnore]
        public ICollection<Admission>? Admissions { get; set; }
    }
}
