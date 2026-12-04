using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http.Resilience;

namespace AIEW.BuildingBlocks.Resilience;

public static class ResilienceExtensions
{
    public static IHttpClientBuilder AddAiewStandardResilience(
        this IHttpClientBuilder httpClientBuilder,
        Action<HttpStandardResilienceOptions>? configureOptions = null)
    {
        httpClientBuilder.AddStandardResilienceHandler(options =>
        {
            options.Retry.MaxRetryAttempts = 3;
            options.Retry.Delay = TimeSpan.FromSeconds(2);
            options.Retry.BackoffType =
                Polly.DelayBackoffType.Exponential;

            options.CircuitBreaker.SamplingDuration =
                TimeSpan.FromSeconds(30);

            options.TotalRequestTimeout.Timeout =
                TimeSpan.FromSeconds(30);

            options.AttemptTimeout.Timeout =
                TimeSpan.FromSeconds(10);

            configureOptions?.Invoke(options);
        });

        return httpClientBuilder;
    }
}
