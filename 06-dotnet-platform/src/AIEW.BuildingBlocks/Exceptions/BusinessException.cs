using AIEW.BuildingBlocks.Abstractions;

namespace AIEW.BuildingBlocks.Exceptions;

public class BusinessException : Exception, IApplicationException
{
    public string ErrorCode { get; }

    public int StatusCode { get; }

    public BusinessException(
        string message,
        string errorCode,
        int statusCode = 400)
        : base(ValidateMessage(message))
    {
        ErrorCode = ValidateErrorCode(errorCode);
        StatusCode = ValidateStatusCode(statusCode);
    }

    private static string ValidateMessage(string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        return message;
    }

    private static string ValidateErrorCode(string errorCode)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(errorCode);
        return errorCode;
    }

    private static int ValidateStatusCode(int statusCode)
    {
        if (statusCode < 100 || statusCode > 599)
        {
            throw new ArgumentOutOfRangeException(
                nameof(statusCode),
                "HTTP status code must be between 100 and 599.");
        }

        return statusCode;
    }
}
