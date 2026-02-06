using Microsoft.AspNetCore.SignalR.Protocol;

namespace ResultService.Models
{
    // This class represents a Patient table in the database
    public class Patient
    {
        // Primary Key: uniquely identifies each patient
        public int PatientId { get; set; }

        // Stores patient's first name (cannot be null)
        public string FirstName { get; set; } = string.Empty;

        // Stores patient's last name (cannot be null)
        public string LastName { get; set; } = string.Empty;

        // Stores patient's email address
        public string Email { get; set; } = string.Empty;

        // Stores patient's phone number (nullable, optional field)
        public string? Phone { get; set; }

        // Stores patient's date of birth
        public DateTime DateOfBirth { get; set; }

        // Stores the date when patient record was created
        public DateTime CreatedAt { get; set; }

        // Navigation Property:
        // One patient can have multiple lab results (One-to-Many relationship)
        public ICollection<LabResult> LabResults { get; set; } = new List<LabResult>();
    }
}

