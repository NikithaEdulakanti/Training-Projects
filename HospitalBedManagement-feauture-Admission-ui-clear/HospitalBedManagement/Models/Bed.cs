namespace HospitalBedManagement.Models
{
    public enum BedStatus
    {
        Available,
        Occupied,
        Cleaning,
        Maintenance
    }

    public enum WardType
    {
        General,
        ICU,
        Emergency,
        Surgical
    }

    public class Bed
    {
        [System.Text.Json.Serialization.JsonPropertyName("id")]
        public int Id { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("bedNumber")]
        public string BedNumber { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("roomNumber")]
        public string RoomNumber { get; set; } = string.Empty;
        
        [System.Text.Json.Serialization.JsonPropertyName("ward")]
        public WardType Ward { get; set; }
        
        [System.Text.Json.Serialization.JsonPropertyName("status")]
        public BedStatus Status { get; set; } = BedStatus.Available;
        
        [System.Text.Json.Serialization.JsonPropertyName("lastStatusUpdate")]
        public DateTime LastStatusUpdate { get; set; } = DateTime.UtcNow;
    }
}
