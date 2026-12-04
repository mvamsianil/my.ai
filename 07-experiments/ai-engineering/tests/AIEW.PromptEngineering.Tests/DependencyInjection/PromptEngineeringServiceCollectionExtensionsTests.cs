using AIEW.PromptEngineering.Abstractions;
using AIEW.PromptEngineering.DependencyInjection;
using AIEW.PromptEngineering.Registry;
using AIEW.PromptEngineering.Templating;
using AIEW.PromptEngineering.Validation;
using Microsoft.Extensions.DependencyInjection;

namespace AIEW.PromptEngineering.Tests.DependencyInjection;

public class PromptEngineeringServiceCollectionExtensionsTests
{
    [Fact]
    public void AddAiewPromptEngineering_RegistersRequiredServices()
    {
        var services = new ServiceCollection();

        services.AddAiewPromptEngineering();

        using var provider = services.BuildServiceProvider();

        Assert.NotNull(provider.GetRequiredService<PromptValidator>());
        Assert.NotNull(provider.GetRequiredService<PromptRenderer>());
        Assert.IsType<PromptRegistry>(
            provider.GetRequiredService<IPromptRegistry>());
    }

    [Fact]
    public void AddAiewPromptEngineering_RegistersSingletonServices()
    {
        var services = new ServiceCollection();

        services.AddAiewPromptEngineering();

        using var provider = services.BuildServiceProvider();

        var firstRegistry = provider.GetRequiredService<IPromptRegistry>();
        var secondRegistry = provider.GetRequiredService<IPromptRegistry>();

        Assert.Same(firstRegistry, secondRegistry);
    }

    [Fact]
    public void AddAiewPromptEngineering_ReturnsSameServiceCollection()
    {
        var services = new ServiceCollection();

        var result = services.AddAiewPromptEngineering();

        Assert.Same(services, result);
    }
}
