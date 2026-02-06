using System;
using System.ComponentModel.DataAnnotations;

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
    }
}
