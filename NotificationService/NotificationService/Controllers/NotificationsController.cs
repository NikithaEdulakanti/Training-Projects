using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using NotificationService.Data;
using NotificationService.Models;

namespace NotificationService.Controllers
{
    // Marks this class as an API Controller
    [ApiController]

    // Base route: api/notifications
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        // Database context for notifications
        private readonly NotificationDbContext _context;

        // Logger for tracking logs and errors
        private readonly ILogger<NotificationsController> _logger;

        // Constructor: dependencies injected by ASP.NET Core
        public NotificationsController(
            NotificationDbContext context,
            ILogger<NotificationsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: api/notifications
        // Returns all notifications
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Notification>>> GetAllNotifications()
        {
            var notifications = await _context.Notifications
                .OrderByDescending(n => n.CreatedAt) // Latest first
                .ToListAsync();

            return Ok(notifications);
        }

        // GET: api/notifications/patient/5
        // Returns notifications for a specific patient
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetPatientNotifications(
            int patientId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.PatientId == patientId) // Filter by patient
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return Ok(notifications);
        }

        // GET: api/notifications/patient/5/unread
        // Returns unread notifications for a patient
        [HttpGet("patient/{patientId}/unread")]
        public async Task<ActionResult<IEnumerable<Notification>>> GetUnreadNotifications(
            int patientId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.PatientId == patientId && !n.IsRead) // Only unread
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();

            return Ok(notifications);
        }

        // POST: api/notifications
        // Creates a new notification (called by Result Service)
        [HttpPost]
        public async Task<ActionResult<Notification>> CreateNotification(
            CreateNotificationDto dto)
        {
            // Map DTO data to Notification entity
            var notification = new Notification
            {
                PatientId = dto.PatientId,
                ResultId = dto.ResultId,
                Title = dto.Title,
                Message = dto.Message,
                NotificationType = dto.NotificationType,
                IsRead = false,              // New notifications are unread
                CreatedAt = DateTime.Now
            };

            // Save notification to database
            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();

            // Log creation
            _logger.LogInformation(
                "Created notification {NotificationId} for patient {PatientId}",
                notification.NotificationId,
                notification.PatientId);

            // Return 201 Created response
            return CreatedAtAction(
                nameof(GetAllNotifications),
                new { id = notification.NotificationId },
                notification);
        }

        // PUT: api/notifications/5/read
        // Marks a notification as read
        [HttpPut("{id}/read")]
        public async Task<IActionResult> MarkAsRead(int id)
        {
            // Find notification by ID
            var notification = await _context.Notifications.FindAsync(id);

            // Return 404 if not found
            if (notification == null)
            {
                return NotFound(new { message = "Notification not found" });
            }

            // Update read status
            notification.IsRead = true;
            await _context.SaveChangesAsync();

            return Ok(new { message = "Notification marked as read" });
        }

        // DELETE: api/notifications/5
        // Deletes a notification
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            // Find notification by ID
            var notification = await _context.Notifications.FindAsync(id);

            // Return 404 if not found
            if (notification == null)
            {
                return NotFound(new { message = "Notification not found" });
            }

            // Remove notification from database
            _context.Notifications.Remove(notification);
            await _context.SaveChangesAsync();

            return Ok(new { message = "Notification deleted" });
        }
    }
}
