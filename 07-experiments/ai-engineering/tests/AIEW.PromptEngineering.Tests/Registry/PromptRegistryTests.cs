using AIEW.PromptEngineering.Models;
using AIEW.PromptEngineering.Registry;

namespace AIEW.PromptEngineering.Tests.Registry;

public class PromptRegistryTests
{
    private readonly PromptRegistry _registry = new();

    private static PromptDefinition CreatePrompt(string version)
    {
        return new PromptDefinition(
            "CodeAssistant",
            "Programming assistant",
            version,
            [
                new PromptMessage(
                    PromptRole.System,
                    "You are a coding assistant.")
            ]);
    }

    [Fact]
    public void Register_ValidPrompt_RegistersSuccessfully()
    {
        var prompt = CreatePrompt("1.0.0");

        _registry.Register(prompt);

        var result = _registry.Get("CodeAssistant", "1.0.0");

        Assert.Equal(prompt, result);
    }

    [Fact]
    public void Register_DuplicateVersion_ThrowsException()
    {
        _registry.Register(CreatePrompt("1.0.0"));

        Assert.Throws<InvalidOperationException>(
            () => _registry.Register(CreatePrompt("1.0.0")));
    }

    [Fact]
    public void Register_InvalidVersion_ThrowsException()
    {
        var prompt = CreatePrompt("invalid-version");

        Assert.Throws<ArgumentException>(
            () => _registry.Register(prompt));
    }

    [Fact]
    public void GetLatest_ReturnsHighestVersion()
    {
        _registry.Register(CreatePrompt("1.0.0"));
        _registry.Register(CreatePrompt("1.2.0"));
        _registry.Register(CreatePrompt("1.1.0"));

        var result = _registry.GetLatest("CodeAssistant");

        Assert.Equal("1.2.0", result.Version);
    }

    [Fact]
    public void Get_IsCaseInsensitiveForPromptName()
    {
        _registry.Register(CreatePrompt("1.0.0"));

        var result = _registry.Get("codeassistant", "1.0.0");

        Assert.Equal("CodeAssistant", result.Name);
    }

    [Fact]
    public void Get_UnknownPrompt_ThrowsException()
    {
        Assert.Throws<KeyNotFoundException>(
            () => _registry.Get("UnknownPrompt", "1.0.0"));
    }

    [Fact]
    public void GetAll_ReturnsAllRegisteredVersions()
    {
        _registry.Register(CreatePrompt("1.0.0"));
        _registry.Register(CreatePrompt("1.1.0"));

        var result = _registry.GetAll();

        Assert.Equal(2, result.Count);
    }
}
