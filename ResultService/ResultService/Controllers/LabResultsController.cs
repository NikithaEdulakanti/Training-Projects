using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ResultService.Data;
using ResultService.Models;
using System.Text;
using System.Text.Json;

namespace ResultService.Controllers
{
    // Marks this class as an API Controller
    [ApiController]

    // Base URL: api/labresults
    [Route("api/[controller]")]
    public class LabResultsController : ControllerBase
    {
        // Database context for accessing tables
        private readonly HcaDbContext _context;

        // Used to call external services (Notification Service)
        private readonly HttpClient _httpClient;

        // Used to log information and errors
        private readonly ILogger<LabResultsController> _logger;

        // Constructor: dependencies are injected by ASP.NET Core
        public LabResultsController(
            HcaDbContext context,
            IHttpClientFactory httpClientFactory,
            ILogger<LabResultsController> logger)
        {
            _context = context;
            _httpClient = httpClientFactory.CreateClient();
            _logger = logger;
        }

        // GET: api/labresults
        // Fetches all lab results from database
        [HttpGet]
        public async Task<ActionResult<IEnumerable<LabResult>>> GetAllResults()
        {
            var results = await _context.LabResults
                .Include(r => r.Patient)        // Load patient details
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/labresults/patient/5
        // Fetches lab results for a specific patient
        [HttpGet("patient/{patientId}")]
        public async Task<ActionResult<IEnumerable<LabResult>>> GetResultsByPatient(int patientId)
        {
            var results = await _context.LabResults
                .Where(r => r.PatientId == patientId) // Filter by patient
                .Include(r => r.Patient)
                .OrderByDescending(r => r.TestedAt)
                .ToListAsync();

            return Ok(results);
        }

        // GET: api/labresults/5
        // Fetches a single lab result by ResultId
        [HttpGet("{id}")]
        public async Task<ActionResult<LabResult>> GetResult(int id)
        {
            var result = await _context.LabResults
                .Include(r => r.Patient)
                .FirstOrDefaultAsync(r => r.ResultId == id);

            // Return 404 if not found
            if (result == null)
            {
                return NotFound(new { message = "Lab result not found" });
            }

            return Ok(result);
        }

        // POST: api/labresults
        // Creates a new lab result and sends notification
        [HttpPost]
        public async Task<ActionResult<LabResult>> CreateResult(LabResult result)
        {
            // Set created date
            result.CreatedAt = DateTime.Now;

            // If TestedAt not provided, set current time
            if (result.TestedAt == default)
            {
                result.TestedAt = DateTime.Now;
            }

            // Save lab result to database
            _context.LabResults.Add(result);
            await _context.SaveChangesAsync();

            // Load related patient details
            await _context.Entry(result)
                .Reference(r => r.Patient)
                .LoadAsync();

            // Call Notification Service
            await SendNotificationAsync(result);

            // Log success message
            _logger.LogInformation(
                "Created lab result {ResultId} for patient {PatientId}",
                result.ResultId,
                result.PatientId);

            // Return 201 Created response
            return CreatedAtAction(
                nameof(GetResult),
                new { id = result.ResultId },
                result);
        }

        // Sends notification to Notification Service
        private async Task SendNotificationAsync(LabResult result)
        {
            try
            {
                // Prepare notification data
                var notification = new NotificationDto
                {
                    PatientId = result.PatientId,
                    ResultId = result.ResultId,
                    Title = result.Status == "Critical"
                        ? $"URGENT: {result.TestName} Result"
                        : $"{result.TestName} Result Ready",
                    Message = $"Your {result.TestName} test result is {result.TestValue} {result.Unit}. " +
                              $"Reference range: {result.ReferenceRange}. Status: {result.Status}.",
                    NotificationType = "LabResult"
                };

                // Convert object to JSON
                var json = JsonSerializer.Serialize(notification);

                // Wrap JSON into HTTP request body
                var content = new StringContent(
                    json, Encoding.UTF8, "application/json");

                // Call Notification Service API
                var response = await _httpClient.PostAsync(
                    "http://localhost:5002/api/notifications",
                    content);

                // Log based on response
                if (response.IsSuccessStatusCode)
                {
                    _logger.LogInformation(
                        "Notification sent for result {ResultId}",
                        result.ResultId);
                }
                else
                {
                    _logger.LogWarning(
                        "Failed to send notification: {StatusCode}",
                        response.StatusCode);
                }
            }
            catch (Exception ex)
            {
                // Log error but don't stop main flow
                _logger.LogError(
                    ex,
                    "Error sending notification for result {ResultId}",
                    result.ResultId);
            }
        }
    }
}
