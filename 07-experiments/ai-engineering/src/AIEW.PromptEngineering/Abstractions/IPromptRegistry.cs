using AIEW.PromptEngineering.Models;

namespace AIEW.PromptEngineering.Abstractions;

public interface IPromptRegistry
{
    void Register(PromptDefinition definition);

    PromptDefinition Get(string name, string version);

    PromptDefinition GetLatest(string name);

    IReadOnlyCollection<PromptDefinition> GetAll();
}
