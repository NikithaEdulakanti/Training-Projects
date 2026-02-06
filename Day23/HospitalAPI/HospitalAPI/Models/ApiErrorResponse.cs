using System.Text.Json.Serialization;

namespace HospitalApi.Models
{
    /// <summary>
    /// Standard error response format (RFC 7807 ProblemDetails compliant)
    /// </summary>
    public class ApiErrorResponse
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "https://hospital-api.com/errors/general";

        [JsonPropertyName("title")]
        public string Title { get; set; } = "An error occurred";

        [JsonPropertyName("status")]
        public int Status { get; set; }

        [JsonPropertyName("detail")]
        public string Detail { get; set; } = string.Empty;

        [JsonPropertyName("instance")]
        public string Instance { get; set; } = string.Empty;

        [JsonPropertyName("traceId")]
        public string TraceId { get; set; } = string.Empty;

        [JsonPropertyName("timestamp")]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        [JsonPropertyName("errorCode")]
        public string ErrorCode { get; set; } = string.Empty;

        [JsonPropertyName("errors")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public Dictionary<string, string[]>? Errors { get; set; }
    }
}
