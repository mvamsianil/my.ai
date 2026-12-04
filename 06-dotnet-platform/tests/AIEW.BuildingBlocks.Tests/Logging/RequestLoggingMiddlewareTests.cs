
using AIEW.BuildingBlocks.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace AIEW.BuildingBlocks.Tests.Logging;

public class RequestLoggingMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_ShouldCallNextMiddleware()
    {
        // Arrange
        var nextMiddlewareCalled = false;

        var middleware = new RequestLoggingMiddleware(
            _ =>
            {
                nextMiddlewareCalled = true;
                return Task.CompletedTask;
            },
            NullLogger<RequestLoggingMiddleware>.Instance);

        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(nextMiddlewareCalled);
    }

    [Fact]
    public async Task InvokeAsync_ShouldPreserveResponseStatusCode()
    {
        // Arrange
        var middleware = new RequestLoggingMiddleware(
            context =>
            {
                context.Response.StatusCode = StatusCodes.Status201Created;
                return Task.CompletedTask;
            },
            NullLogger<RequestLoggingMiddleware>.Instance);

        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.Equal(
            StatusCodes.Status201Created,
            context.Response.StatusCode);
    }

    [Fact]
    public async Task InvokeAsync_ShouldPropagateExceptions()
    {
        // Arrange
        var expectedException = new InvalidOperationException(
            "Test exception.");

        var middleware = new RequestLoggingMiddleware(
            _ => throw expectedException,
            NullLogger<RequestLoggingMiddleware>.Instance);

        var context = new DefaultHttpContext();

        // Act & Assert
        var actualException = await Assert.ThrowsAsync<InvalidOperationException>(
            () => middleware.InvokeAsync(context));

        Assert.Same(expectedException, actualException);
    }
}
