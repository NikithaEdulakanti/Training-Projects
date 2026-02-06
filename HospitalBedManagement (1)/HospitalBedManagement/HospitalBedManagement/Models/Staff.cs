using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalBedManagement.Models
{
    public enum StaffRole
    {
        Doctor,
        Nurse,
        Admin,
        Receptionist
    }

    [Table("Staff", Schema = "HBM")]
    public class Staff
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public StaffRole Role { get; set; }

        public string? Specialty { get; set; } // E.g. Cardiology, Neurology for Doctors

        public string? EmployeeId { get; set; } // Official ID

        // Navigation
        [System.Text.Json.Serialization.JsonIgnore]
        public ICollection<Admission>? DoctorAdmissions { get; set; }
        
        [System.Text.Json.Serialization.JsonIgnore]
        public ICollection<Admission>? NurseAdmissions { get; set; }
    }
}
