namespace ResultService.Models
{
    // DTO (Data Transfer Object):
    // Used to send notification data between services or layers
    public class NotificationDto
    {
        // Patient ID related to this notification
        public int PatientId { get; set; }

        // Lab Result ID that triggered this notification
        public int ResultId { get; set; }

        // Short heading shown in the notification
        public string Title { get; set; } = string.Empty;

        // Detailed notification message content
        public string Message { get; set; } = string.Empty;

        // Type of notification (default is LabResult)
        public string NotificationType { get; set; } = "LabResult";
    }
}
