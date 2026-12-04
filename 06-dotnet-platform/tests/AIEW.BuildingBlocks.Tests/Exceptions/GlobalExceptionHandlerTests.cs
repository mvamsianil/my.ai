using AIEW.BuildingBlocks.Exceptions;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace AIEW.BuildingBlocks.Tests.Exceptions;

public class GlobalExceptionHandlerTests
{
    private readonly GlobalExceptionHandler _handler =
        new(NullLogger<GlobalExceptionHandler>.Instance);

    [Fact]
    public async Task TryHandleAsync_WithBusinessException_ShouldReturnExpectedStatusCode()
    {
        // Arrange
        var context = new DefaultHttpContext
        {
            Response =
            {
                Body = new MemoryStream()
            }
        };

        var exception = new BusinessException(
            "Insufficient balance.",
            "INSUFFICIENT_BALANCE",
            400);

        // Act
        var result = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(400, context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_ShouldReturnInternalServerError()
    {
        // Arrange
        var context = new DefaultHttpContext();

        var exception = new InvalidOperationException(
            "Internal database connection failure.");

        // Act
        var result = await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.True(result);
        Assert.Equal(500, context.Response.StatusCode);
    }

    [Fact]
    public async Task TryHandleAsync_WithBusinessException_ShouldIncludeErrorCode()
    {
        // Arrange
        await using var responseBody = new MemoryStream();

        var context = new DefaultHttpContext();
        context.Response.Body = responseBody;

        var exception = new BusinessException(
            "Order not found.",
            "ORDER_NOT_FOUND",
            404);

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        Assert.Equal(404, context.Response.StatusCode);
        Assert.Equal(
            "application/json",
            context.Response.ContentType?.Split(';')[0]);

        Assert.True(responseBody.Length > 0);

        context.Response.Body.Position = 0;

        using var document = await System.Text.Json.JsonDocument.ParseAsync(
            context.Response.Body);

        var errorCode = document.RootElement
            .GetProperty("errorCode")
            .GetString();

        Assert.Equal("ORDER_NOT_FOUND", errorCode);
    }

    [Fact]
    public async Task TryHandleAsync_WithUnexpectedException_ShouldNotExposeInternalDetails()
    {
        // Arrange
        await using var responseBody = new MemoryStream();

        var context = new DefaultHttpContext();
        context.Response.Body = responseBody;

        var exception = new InvalidOperationException(
            "Database password is incorrect.");

        // Act
        await _handler.TryHandleAsync(
            context,
            exception,
            CancellationToken.None);

        // Assert
        responseBody.Position = 0;

        using var document = await System.Text.Json.JsonDocument.ParseAsync(
            responseBody);

        var detail = document.RootElement
            .GetProperty("detail")
            .GetString();

        Assert.Equal(
            "An internal server error occurred.",
            detail);

        Assert.DoesNotContain(
            "Database password",
            detail);
    }
}
