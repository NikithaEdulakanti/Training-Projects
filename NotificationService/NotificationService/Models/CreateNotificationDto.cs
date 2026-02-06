namespace NotificationService.Models
{
    public class CreateNotificationDto
    {
        public int PatientId { get; set; }
        public int ResultId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string NotificationType { get; set; } = "LabResult";
    }
}
