using AIEW.PromptEngineering.Abstractions;
using AIEW.PromptEngineering.Registry;
using AIEW.PromptEngineering.Templating;
using AIEW.PromptEngineering.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace AIEW.PromptEngineering.DependencyInjection;

public static class PromptEngineeringServiceCollectionExtensions
{
    public static IServiceCollection AddAiewPromptEngineering(
        this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);

        services.AddSingleton<PromptValidator>();
        services.AddSingleton<PromptRenderer>();

        services.AddSingleton<IPromptRegistry, PromptRegistry>();

        return services;
    }
}
