using AIEW.PromptEngineering.Models;
using AIEW.PromptEngineering.Templating;

namespace AIEW.PromptEngineering.Tests.Templating;

public class PromptRendererTests
{
    private readonly PromptRenderer _renderer = new();

    private static PromptDefinition CreateDefinition()
    {
        return new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            "1.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    "You are a {role} specializing in {technology}."),
                new PromptMessage(
                    PromptRole.User,
                    "Explain {topic}.")
            ],
            [
                new PromptVariable("role"),
                new PromptVariable("technology"),
                new PromptVariable("topic")
            ]);
    }

    [Fact]
    public void Render_ValidValues_ReplacesPlaceholders()
    {
        var definition = CreateDefinition();

        var values = new Dictionary<string, string?>
        {
            ["role"] = "Technical Architect",
            ["technology"] = ".NET",
            ["topic"] = "Microservices"
        };

        var result = _renderer.Render(definition, values);

        Assert.Equal(2, result.Count);

        Assert.Equal(
            "You are a Technical Architect specializing in .NET.",
            result[0].Content);

        Assert.Equal(
            "Explain Microservices.",
            result[1].Content);
    }

    [Fact]
    public void Render_PreservesMessageRoles()
    {
        var definition = CreateDefinition();

        var values = new Dictionary<string, string?>
        {
            ["role"] = "Developer",
            ["technology"] = "C#",
            ["topic"] = "LINQ"
        };

        var result = _renderer.Render(definition, values);

        Assert.Equal(PromptRole.System, result[0].Role);
        Assert.Equal(PromptRole.User, result[1].Role);
    }

    [Fact]
    public void Render_MissingRequiredVariable_ThrowsException()
    {
        var definition = CreateDefinition();

        var values = new Dictionary<string, string?>
        {
            ["role"] = "Developer",
            ["technology"] = ".NET"
        };

        var exception = Assert.Throws<InvalidOperationException>(
            () => _renderer.Render(definition, values));

        Assert.Contains("topic", exception.Message);
    }

    [Fact]
    public void Render_OptionalVariable_UsesDefaultValue()
    {
        var definition = new PromptDefinition(
            "Greeting",
            "Greeting prompt",
            "1.0",
            [
                new PromptMessage(
                    PromptRole.User,
                    "Hello {name}, welcome to {platform}.")
            ],
            [
                new PromptVariable("name"),
                new PromptVariable(
                    "platform",
                    IsRequired: false,
                    DefaultValue: "AIEW")
            ]);

        var values = new Dictionary<string, string?>
        {
            ["name"] = "Developer"
        };

        var result = _renderer.Render(definition, values);

        Assert.Equal(
            "Hello Developer, welcome to AIEW.",
            result[0].Content);
    }

    [Fact]
    public void Render_UnknownVariable_ThrowsException()
    {
        var definition = CreateDefinition();

        var values = new Dictionary<string, string?>
        {
            ["role"] = "Developer",
            ["technology"] = ".NET",
            ["topic"] = "LINQ",
            ["unknown"] = "value"
        };

        Assert.Throws<ArgumentException>(
            () => _renderer.Render(definition, values));
    }

    [Fact]
    public void Render_ValueContainingDollarSymbols_PreservesValue()
    {
        var definition = new PromptDefinition(
            "PricePrompt",
            "Price explanation",
            "1.0",
            [
                new PromptMessage(
                    PromptRole.User,
                    "Explain this price: {price}")
            ],
            [
                new PromptVariable("price")
            ]);

        var values = new Dictionary<string, string?>
        {
            ["price"] = "$100 and $200"
        };

        var result = _renderer.Render(definition, values);

        Assert.Equal(
            "Explain this price: $100 and $200",
            result[0].Content);
    }
}
