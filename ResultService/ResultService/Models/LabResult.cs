namespace ResultService.Models
{
    // This class represents a Lab Result table in the database
    public class LabResult
    {
        // Primary Key: uniquely identifies each lab result
        public int ResultId { get; set; }

        // Foreign Key: links this lab result to a specific patient
        public int PatientId { get; set; }

        // Name of the lab test (e.g., Blood Sugar, Hemoglobin)
        public string TestName { get; set; } = string.Empty;

        // Actual test value received from lab
        public string TestValue { get; set; } = string.Empty;

        // Unit of measurement (e.g., mg/dL, g/dL)
        public string Unit { get; set; } = string.Empty;

        // Normal reference range for the test
        public string ReferenceRange { get; set; } = string.Empty;

        // Result status: Normal, Abnormal, or Critical
        public string Status { get; set; } = string.Empty;

        // Date and time when the test was conducted
        public DateTime TestedAt { get; set; }

        // Date and time when the record was saved in the system
        public DateTime CreatedAt { get; set; }

        // Navigation Property:
        // Each lab result belongs to one patient (Many-to-One relationship)
        public Patient? Patient { get; set; }
    }
}
