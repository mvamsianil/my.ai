
using AIEW.BuildingBlocks.Abstractions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;

namespace AIEW.BuildingBlocks.Exceptions;

public sealed class GlobalExceptionHandler(
    ILogger<GlobalExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var statusCode = exception is IApplicationException applicationException
            ? applicationException.StatusCode
            : StatusCodes.Status500InternalServerError;

        var errorCode = exception is IApplicationException appException
            ? appException.ErrorCode
            : "INTERNAL_SERVER_ERROR";

        logger.LogError(
            exception,
            "An exception occurred. ErrorCode: {ErrorCode}",
            errorCode);

        var problemDetails = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == 500
                ? "An unexpected error occurred."
                : exception.Message,
            Detail = statusCode == 500
                ? "An internal server error occurred."
                : exception.Message,
            Instance = httpContext.Request.Path
        };

        problemDetails.Extensions["errorCode"] = errorCode;

        httpContext.Response.StatusCode = statusCode;

        await httpContext.Response.WriteAsJsonAsync(
            problemDetails,
            cancellationToken);

        return true;
    }
}
