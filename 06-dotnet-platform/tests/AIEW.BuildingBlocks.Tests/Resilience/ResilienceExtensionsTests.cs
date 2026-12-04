using System.Net;
using AIEW.BuildingBlocks.Resilience;
using Microsoft.Extensions.DependencyInjection;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace AIEW.BuildingBlocks.Tests.Resilience;

public class ResilienceExtensionsTests
{
    [Fact]
    public async Task AddAiewStandardResilience_ShouldRetryTransientFailures()
    {
        // Arrange
        var handler = new TransientFailureHandler();

        var services = new ServiceCollection();

        services
            .AddHttpClient("TestClient")
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .AddAiewStandardResilience(options =>
            {
                options.Retry.Delay = TimeSpan.FromMilliseconds(10);
            });

        using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient("TestClient");

        // Act
        var response = await client.GetAsync("https://example.com");

        // Assert
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, handler.RequestCount);
    }

    private sealed class TransientFailureHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestCount++;

            var statusCode = RequestCount < 3
                ? HttpStatusCode.ServiceUnavailable
                : HttpStatusCode.OK;

            return Task.FromResult(
                new HttpResponseMessage(statusCode));
        }
    }

    [Fact]
    public async Task AddAiewStandardResilience_ShouldStopAfterMaximumRetries()
    {
        // Arrange
        var handler = new PersistentFailureHandler();

        var services = new ServiceCollection();

        services
            .AddHttpClient("TestClient")
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .AddAiewStandardResilience(options =>
            {
                options.Retry.Delay = TimeSpan.FromMilliseconds(10);
            });

        using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient("TestClient");

        // Act
        var response = await client.GetAsync("https://example.com");

        // Assert
        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            response.StatusCode);

        Assert.Equal(4, handler.RequestCount);
    }

    private sealed class PersistentFailureHandler : HttpMessageHandler
    {
        public int RequestCount { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            RequestCount++;

            return Task.FromResult(
                new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));
        }
    }

    [Fact]
    public async Task AddAiewStandardResilience_ShouldOpenCircuitAfterRepeatedFailures()
    {
        // Arrange
        var handler = new PersistentFailureHandler();

        var services = new ServiceCollection();

        services
            .AddHttpClient("TestClient")
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .AddAiewStandardResilience(options =>
            {
                options.Retry.MaxRetryAttempts = 1;
                options.Retry.Delay = TimeSpan.FromMilliseconds(10);

                options.CircuitBreaker.MinimumThroughput = 2;
                options.CircuitBreaker.FailureRatio = 0.5;
                options.CircuitBreaker.SamplingDuration =
                    TimeSpan.FromSeconds(3);
                options.CircuitBreaker.BreakDuration =
                    TimeSpan.FromSeconds(5);

                options.AttemptTimeout.Timeout =
                    TimeSpan.FromSeconds(1);
            });

        using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient("TestClient");

        // Act
        using var firstResponse =
            await client.GetAsync("https://example.com");

        // Assert
        Assert.Equal(
            HttpStatusCode.ServiceUnavailable,
            firstResponse.StatusCode);

        // The circuit should now be open.
        await Assert.ThrowsAsync<BrokenCircuitException>(
            () => client.GetAsync("https://example.com"));

        // Only two requests should reach the downstream handler.
        Assert.Equal(2, handler.RequestCount);
    }

    [Fact]
    public async Task AddAiewStandardResilience_ShouldTimeoutSlowRequests()
    {
        // Arrange
        var handler = new SlowResponseHandler();

        var services = new ServiceCollection();

        services
            .AddHttpClient("TestClient")
            .ConfigurePrimaryHttpMessageHandler(() => handler)
            .AddAiewStandardResilience(options =>
            {
                options.Retry.MaxRetryAttempts = 1;

                options.AttemptTimeout.Timeout =
                    TimeSpan.FromMilliseconds(200);

                options.TotalRequestTimeout.Timeout =
                    TimeSpan.FromSeconds(2);

                options.CircuitBreaker.SamplingDuration =
                    TimeSpan.FromSeconds(5);
            });

        using var provider = services.BuildServiceProvider();

        var factory = provider.GetRequiredService<IHttpClientFactory>();
        var client = factory.CreateClient("TestClient");

        // Act & Assert
        await Assert.ThrowsAsync<TimeoutRejectedException>(
            () => client.GetAsync("https://example.com"));
    }

    private sealed class SlowResponseHandler : HttpMessageHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            await Task.Delay(
                TimeSpan.FromSeconds(5),
                cancellationToken);

            return new HttpResponseMessage(HttpStatusCode.OK);
        }
    }


}
