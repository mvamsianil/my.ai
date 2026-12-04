using Microsoft.Extensions.DependencyInjection;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace AIEW.BuildingBlocks.Telemetry;

public static class ObservabilityExtensions
{
    public static IServiceCollection AddAiewObservability(
        this IServiceCollection services,
        string serviceName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(serviceName);

        services.AddOpenTelemetry()
            .ConfigureResource(resource =>
                resource.AddService(serviceName: serviceName))
            .WithTracing(tracing =>
            {
                tracing
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddSource(AiewActivitySource.Name)
                    .AddConsoleExporter();
            });

        return services;
    }
}
