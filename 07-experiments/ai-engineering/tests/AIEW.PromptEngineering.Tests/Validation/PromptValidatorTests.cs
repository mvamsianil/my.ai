using AIEW.PromptEngineering.Models;
using AIEW.PromptEngineering.Validation;

namespace AIEW.PromptEngineering.Tests.Validation;

public class PromptValidatorTests
{
    private readonly PromptValidator _validator = new();

    [Fact]
    public void Validate_ValidPrompt_ReturnsSuccess()
    {
        var definition = new PromptDefinition(
            "CodeAssistant",
            "Assists with programming questions",
            "1.0",
            [
                new PromptMessage(
                    PromptRole.System,
                    "You are a {role} specializing in {technology}.")
            ],
            [
                new PromptVariable("role"),
                new PromptVariable("technology")
            ]);

        var result = _validator.Validate(definition);

        Assert.True(result.IsValid);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_UndefinedVariable_ReturnsError()
    {
        var definition = new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            "1.0",
            [
                new PromptMessage(
                    PromptRole.User,
                    "Explain {topic}.")
            ]);

        var result = _validator.Validate(definition);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.Contains("Undefined prompt variable"));
    }

    [Fact]
    public void Validate_DuplicateVariables_ReturnsError()
    {
        var definition = new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            "1.0",
            [
                new PromptMessage(PromptRole.User, "Hello")
            ],
            [
                new PromptVariable("topic"),
                new PromptVariable("Topic")
            ]);

        var result = _validator.Validate(definition);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.Contains("Duplicate variable"));
    }

    [Fact]
    public void Validate_InvalidVariableName_ReturnsError()
    {
        var definition = new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            "1.0",
            [
                new PromptMessage(PromptRole.User, "Hello")
            ],
            [
                new PromptVariable("invalid-name")
            ]);

        var result = _validator.Validate(definition);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.Contains("invalid name"));
    }

    [Fact]
    public void Validate_EmptyMessages_ReturnsError()
    {
        var definition = new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            "1.0",
            []);

        var result = _validator.Validate(definition);

        Assert.False(result.IsValid);
        Assert.Contains(
            result.Errors,
            error => error.Contains("At least one prompt message"));
    }
}
