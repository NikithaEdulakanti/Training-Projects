using Polly;
using Polly.CircuitBreaker;

namespace HospitalResilience.Services
{
    public class DoctorAvailability
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public bool IsAvailable { get; set; }
        public List<string> AvailableSlots { get; set; } = new();
        public string Source { get; set; } = "Live";
    }

    public class DoctorService
    {
        private readonly ILogger<DoctorService> _logger;
        private readonly AsyncCircuitBreakerPolicy _circuitBreaker;

        // Cache for fallback
        private static readonly Dictionary<int, DoctorAvailability> _cache = new();

        public DoctorService(ILogger<DoctorService> logger)
        {
            _logger = logger;

            // Circuit breaker: Open after 2 failures, stay open for 15 seconds
            _circuitBreaker = Policy
                .Handle<Exception>()
                .CircuitBreakerAsync(
                    exceptionsAllowedBeforeBreaking: 2,
                    durationOfBreak: TimeSpan.FromSeconds(15),
                    onBreak: (ex, duration) =>
                    {
                        _logger.LogWarning("Doctor service circuit OPEN for {Duration}s",
                            duration.TotalSeconds);
                    },
                    onReset: () =>
                    {
                        _logger.LogInformation("Doctor service circuit CLOSED");
                    });
        }

        public async Task<DoctorAvailability> GetAvailabilityAsync(int doctorId)
        {
            try
            {
                return await _circuitBreaker.ExecuteAsync(async () =>
                {
                    // Simulate external call
                    await Task.Delay(100);

                    // Simulate 40% failure
                    if (Random.Shared.NextDouble() < 0.4)
                    {
                        throw new Exception("Doctor scheduling service unavailable");
                    }

                    var availability = new DoctorAvailability
                    {
                        DoctorId = doctorId,
                        DoctorName = $"Dr. Sharma #{doctorId}",
                        IsAvailable = true,
                        AvailableSlots = new List<string>
                        {
                            "10:00 AM", "11:00 AM", "2:00 PM", "4:00 PM"
                        },
                        Source = "Live"
                    };

                    // Cache it
                    _cache[doctorId] = availability;

                    return availability;
                });
            }
            catch (BrokenCircuitException)
            {
                _logger.LogWarning("Circuit is open, returning cached data for Doctor {Id}", doctorId);

                // Return cached data
                if (_cache.TryGetValue(doctorId, out var cached))
                {
                    cached.Source = "Cached";
                    return cached;
                }

                // Return fallback
                return new DoctorAvailability
                {
                    DoctorId = doctorId,
                    DoctorName = $"Dr. #{doctorId}",
                    IsAvailable = false,
                    AvailableSlots = new List<string>(),
                    Source = "Fallback - Service Unavailable"
                };
            }
            catch (Exception ex)
            {
                _logger.LogWarning("Doctor service failed: {Error}", ex.Message);
                throw;
            }
        }
    }
}
