
using System.Diagnostics;
using AIEW.BuildingBlocks.Logging;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace AIEW.BuildingBlocks.Tests.Logging;

public class CorrelationIdMiddlewareTests
{
    [Fact]
    public async Task InvokeAsync_ShouldAddCorrelationIdToResponseHeader()
    {
        // Arrange
        var context = new DefaultHttpContext();
        var expectedCorrelationId = context.TraceIdentifier;

        var middleware = new CorrelationIdMiddleware(
            _ => Task.CompletedTask,
            NullLogger<CorrelationIdMiddleware>.Instance);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.Equal(
            expectedCorrelationId,
            context.Response.Headers["X-Correlation-ID"].ToString());
    }

    [Fact]
    public async Task InvokeAsync_ShouldCallNextMiddleware()
    {
        // Arrange
        var nextMiddlewareCalled = false;

        var middleware = new CorrelationIdMiddleware(
            _ =>
            {
                nextMiddlewareCalled = true;
                return Task.CompletedTask;
            },
            NullLogger<CorrelationIdMiddleware>.Instance);

        var context = new DefaultHttpContext();

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.True(nextMiddlewareCalled);
    }

    [Fact]
    public async Task InvokeAsync_ShouldUseActivityTraceIdWhenAvailable()
    {
        // Arrange
        using var activity = new Activity("TestActivity");
        activity.Start();

        var expectedCorrelationId = activity.TraceId.ToString();

        var context = new DefaultHttpContext();

        var middleware = new CorrelationIdMiddleware(
            _ => Task.CompletedTask,
            NullLogger<CorrelationIdMiddleware>.Instance);

        // Act
        await middleware.InvokeAsync(context);

        // Assert
        Assert.Equal(
            expectedCorrelationId,
            context.Response.Headers["X-Correlation-ID"].ToString());
    }
}
