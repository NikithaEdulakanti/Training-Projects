using System.Net;
using System.Text.Json;
using HospitalApi.Exceptions;
using HospitalApi.Models;

namespace HospitalApi.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                // Continue to next middleware/controller
                await _next(context);
            }
            catch (Exception ex)
            {
                // Handle the exception
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Generate trace ID for tracking
            var traceId = context.TraceIdentifier;

            // Create error response based on exception type
            var errorResponse = exception switch
            {
                NotFoundException notFound => new ApiErrorResponse
                {
                    Type = "https://hospital-api.com/errors/not-found",
                    Title = "Resource Not Found",
                    Status = 404,
                    Detail = notFound.Message,
                    ErrorCode = notFound.ErrorCode,
                    Instance = context.Request.Path,
                    TraceId = traceId
                },

                ValidationException validation => new ApiErrorResponse
                {
                    Type = "https://hospital-api.com/errors/validation",
                    Title = "Validation Failed",
                    Status = 400,
                    Detail = validation.Message,
                    ErrorCode = validation.ErrorCode,
                    Errors = validation.Errors,
                    Instance = context.Request.Path,
                    TraceId = traceId
                },

                BusinessRuleException business => new ApiErrorResponse
                {
                    Type = "https://hospital-api.com/errors/business-rule",
                    Title = "Business Rule Violation",
                    Status = 422,
                    Detail = business.Message,
                    ErrorCode = business.ErrorCode,
                    Instance = context.Request.Path,
                    TraceId = traceId
                },

                ApiException api => new ApiErrorResponse
                {
                    Type = "https://hospital-api.com/errors/api-error",
                    Title = "API Error",
                    Status = api.StatusCode,
                    Detail = api.Message,
                    ErrorCode = api.ErrorCode,
                    Instance = context.Request.Path,
                    TraceId = traceId
                },

                // Unknown exceptions - don't expose details in production
                _ => new ApiErrorResponse
                {
                    Type = "https://hospital-api.com/errors/internal",
                    Title = "Internal Server Error",
                    Status = 500,
                    Detail = "An unexpected error occurred. Please contact support with the trace ID.",
                    ErrorCode = "INTERNAL_ERROR",
                    Instance = context.Request.Path,
                    TraceId = traceId
                }
            };

            // LOG THE ERROR with structured data
            using (_logger.BeginScope(new Dictionary<string, object>
            {
                ["TraceId"] = traceId,
                ["Path"] = context.Request.Path.ToString(),
                ["Method"] = context.Request.Method,
                ["StatusCode"] = errorResponse.Status,
                ["ErrorCode"] = errorResponse.ErrorCode
            }))
            {
                if (errorResponse.Status >= 500)
                {
                    // Server errors - log full exception
                    _logger.LogError(exception,
                        "Server error occurred. TraceId: {TraceId}, Path: {Path}",
                        traceId, context.Request.Path);
                }
                else
                {
                    // Client errors - log warning only
                    _logger.LogWarning(
                        "Client error occurred. TraceId: {TraceId}, Path: {Path}, Message: {Message}",
                        traceId, context.Request.Path, exception.Message);
                }
            }

            // Send response
            context.Response.ContentType = "application/problem+json";
            context.Response.StatusCode = errorResponse.Status;

            var json = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(json);
        }
    }

    // Extension method for clean registration
    public static class GlobalExceptionMiddlewareExtensions
    {
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<GlobalExceptionMiddleware>();
        }
    }
}
