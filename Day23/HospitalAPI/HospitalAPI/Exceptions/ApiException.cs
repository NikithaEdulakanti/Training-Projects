namespace HospitalApi.Exceptions
{
    /// <summary>
    /// Base exception for all API errors
    /// </summary>
    public class ApiException : Exception
    {
        public int StatusCode { get; }
        public string ErrorCode { get; }

        public ApiException(string message, int statusCode = 500, string errorCode = "INTERNAL_ERROR")
            : base(message)
        {
            StatusCode = statusCode;
            ErrorCode = errorCode;
        }
    }

    /// <summary>
    /// Thrown when a requested resource is not found
    /// </summary>
    public class NotFoundException : ApiException
    {
        public NotFoundException(string resource, object id)
            : base($"{resource} with ID {id} was not found", 404, "NOT_FOUND")
        {
        }
    }

    /// <summary>
    /// Thrown when validation fails
    /// </summary>
    public class ValidationException : ApiException
    {
        public Dictionary<string, string[]> Errors { get; }

        public ValidationException(Dictionary<string, string[]> errors)
            : base("One or more validation errors occurred", 400, "VALIDATION_ERROR")
        {
            Errors = errors;
        }
    }

    /// <summary>
    /// Thrown when business rule is violated
    /// </summary>
    public class BusinessRuleException : ApiException
    {
        public BusinessRuleException(string message)
            : base(message, 422, "BUSINESS_RULE_VIOLATION")
        {
        }
    }
}
