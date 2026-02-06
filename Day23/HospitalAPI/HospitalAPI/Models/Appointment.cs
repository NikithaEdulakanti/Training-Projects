namespace HospitalApi.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public int PatientId { get; set; }
        public int DoctorId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string TimeSlot { get; set; } = string.Empty;  // e.g., "10:00 AM - 10:30 AM"
        public string Purpose { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;    // Scheduled, Completed, Cancelled
        public string Notes { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
    }
}
