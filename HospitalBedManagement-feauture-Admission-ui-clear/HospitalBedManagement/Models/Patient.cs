using System.ComponentModel.DataAnnotations;

namespace HospitalBedManagement.Models
{
    public class Patient
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Name is required.")]
        [RegularExpression(@"^[a-zA-Z\s]*$", ErrorMessage = "Name can only contain letters and spaces.")]
        [System.Text.Json.Serialization.JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Age is required.")]
        [Range(0, 120, ErrorMessage = "Age must be between 0 and 120.")]
        [System.Text.Json.Serialization.JsonPropertyName("age")]
        public int Age { get; set; }

        [Required(ErrorMessage = "Gender is required.")]
        [System.Text.Json.Serialization.JsonPropertyName("gender")]
        public string Gender { get; set; } = string.Empty;

        [System.Text.Json.Serialization.JsonPropertyName("contactNumber")]
        public string ContactNumber { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("emergencyContact")]
        public string EmergencyContact { get; set; } = string.Empty;

        [Required(ErrorMessage = "Medical condition is required.")]
        [System.Text.Json.Serialization.JsonPropertyName("medicalCondition")]
        public string MedicalCondition { get; set; } = string.Empty;
    }
}
