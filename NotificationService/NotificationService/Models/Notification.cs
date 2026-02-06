namespace NotificationService.Models
{
    public class Notification
    {
        public int NotificationId { get; set; }
        public int PatientId { get; set; }
        public int ResultId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string NotificationType { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}

