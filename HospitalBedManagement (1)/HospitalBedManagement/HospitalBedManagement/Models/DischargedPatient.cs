using System;
using System.ComponentModel.DataAnnotations;

namespace HospitalBedManagement.Models
{
    public class DischargedPatient
    {
        public int Id { get; set; }
        public int? AdmissionId { get; set; }
        public int? PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int Age { get; set; }
        public string Gender { get; set; } = string.Empty;
        public DateTime AdmissionDate { get; set; }
        public DateTime DischargeDate { get; set; }
        public string MedicalCondition { get; set; } = string.Empty;
        public string BedNumber { get; set; } = string.Empty;
        public string? Notes { get; set; }
    }
}
