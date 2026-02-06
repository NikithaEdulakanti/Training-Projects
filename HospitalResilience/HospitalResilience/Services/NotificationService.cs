using Polly;
using Polly.Retry;

namespace HospitalResilience.Services
{
    /// <summary>
    /// Service to send patient notifications (SMS, Email)
    /// Uses Polly for resilience
    /// </summary>
    public class NotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        // Define retry policy inline for this service
        private readonly AsyncRetryPolicy _retryPolicy;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;

            // Configure retry policy: 3 retries with exponential backoff
            _retryPolicy = Policy
                .Handle<Exception>()
                .WaitAndRetryAsync(
                    retryCount: 3,
                    sleepDurationProvider: attempt => TimeSpan.FromSeconds(Math.Pow(2, attempt - 1)),
                    onRetry: (exception, timespan, retryAttempt, context) =>
                    {
                        _logger.LogWarning("📱 SMS Retry #{Attempt} after {Delay}s. Error: {Error}",
                            retryAttempt, timespan.TotalSeconds, exception.Message);
                    });
        }

        /// <summary>
        /// Send SMS notification with retry resilience
        /// </summary>
        public async Task<bool> SendSmsAsync(string phoneNumber, string message)
        {
            _logger.LogInformation("📱 Sending SMS to {Phone}: {Message}", phoneNumber, message);

            try
            {
                // Execute with retry policy
                await _retryPolicy.ExecuteAsync(async () =>
                {
                    // Simulate SMS gateway call
                    await SimulateSmsGateway(phoneNumber, message);
                });

                _logger.LogInformation("SMS sent successfully to {Phone}", phoneNumber);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError("SMS failed after all retries to {Phone}: {Error}",
                    phoneNumber, ex.Message);

                // Don't throw - notification failure shouldn't break main flow
                return false;
            }
        }

        private async Task SimulateSmsGateway(string phone, string message)
        {
            // Simulate 30% failure rate
            await Task.Delay(100);

            if (Random.Shared.NextDouble() < 0.3)
            {
                throw new Exception("SMS Gateway timeout");
            }
        }
    }
}
