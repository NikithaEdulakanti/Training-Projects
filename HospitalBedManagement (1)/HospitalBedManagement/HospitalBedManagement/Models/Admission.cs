using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HospitalBedManagement.Models
{
    public class Admission
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public int Id { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("patientId")]
        public int PatientId { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("patient")]
        public Patient? Patient { get; set; }

        [Required(ErrorMessage = "Bed selection is required.")]
        [System.Text.Json.Serialization.JsonPropertyName("bedId")]
        public int BedId { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("bed")]
        public Bed? Bed { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("admissionDate")]
        public DateTime AdmissionDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "Predicted discharge date is required.")]
        [System.Text.Json.Serialization.JsonPropertyName("predictedDischargeDate")]
        public DateTime PredictedDischargeDate { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("isDischarged")]
        public bool IsDischarged { get; set; } = false;
        
        [System.Text.Json.Serialization.JsonPropertyName("actualDischargeDate")]
        public DateTime? ActualDischargeDate { get; set; }

        // Staff Assignment (FKs)
        public int? DoctorId { get; set; }
        [ForeignKey("DoctorId")]
        public Staff? Doctor { get; set; }

        public int? NurseId { get; set; }
        [ForeignKey("NurseId")]
        public Staff? Nurse { get; set; }

        // Legacy/Display (Synced via Logic)
        [System.Text.Json.Serialization.JsonPropertyName("assignedDoctor")]
        public string? AssignedDoctor { get; set; }

        [System.Text.Json.Serialization.JsonPropertyName("assignedNurse")]
        public string? AssignedNurse { get; set; }
    }
}
