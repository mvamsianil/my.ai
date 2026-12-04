using AIEW.PromptEngineering.Catalog;
using AIEW.PromptEngineering.Validation;

namespace AIEW.PromptEngineering.Tests.Catalog;

public class SoftwareEngineeringPromptCatalogTests
{
    private readonly PromptValidator _validator = new();

    [Fact]
    public void CreateAll_ReturnsFourPrompts()
    {
        var prompts = SoftwareEngineeringPromptCatalog.CreateAll();

        Assert.Equal(4, prompts.Count);
    }

    [Fact]
    public void CreateAll_ReturnsUniquePromptNames()
    {
        var prompts = SoftwareEngineeringPromptCatalog.CreateAll();

        var names = prompts.Select(p => p.Name).ToList();

        Assert.Equal(names.Count, names.Distinct().Count());
    }

    [Fact]
    public void CreateAll_AllPromptsAreValid()
    {
        var prompts = SoftwareEngineeringPromptCatalog.CreateAll();

        foreach (var prompt in prompts)
        {
            var result = _validator.Validate(prompt);

            Assert.True(
                result.IsValid,
                $"{prompt.Name}: {string.Join("; ", result.Errors)}");
        }
    }

    [Theory]
    [InlineData("SoftwareDeveloper")]
    [InlineData("CodeReviewer")]
    [InlineData("SolutionArchitect")]
    [InlineData("DebuggingAssistant")]
    public void CreateAll_ContainsExpectedPrompt(string promptName)
    {
        var prompts = SoftwareEngineeringPromptCatalog.CreateAll();

        Assert.Contains(prompts, p => p.Name == promptName);
    }

    [Fact]
    public void CreateAll_AllPromptsHaveVersion()
    {
        var prompts = SoftwareEngineeringPromptCatalog.CreateAll();

        Assert.All(
            prompts,
            prompt => Assert.Equal("1.0.0", prompt.Version));
    }
}
