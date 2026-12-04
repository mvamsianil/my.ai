using AIEW.PromptEngineering.Abstractions;
using AIEW.PromptEngineering.Models;

namespace AIEW.PromptEngineering.Registry;

public sealed class PromptRegistry : IPromptRegistry
{
    private readonly Dictionary<string, SortedDictionary<Version, PromptDefinition>>
        _prompts = new(StringComparer.OrdinalIgnoreCase);

    private readonly Lock _lock = new();

    public void Register(PromptDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        if (!Version.TryParse(definition.Version, out var version))
        {
            throw new ArgumentException(
                $"Invalid prompt version: '{definition.Version}'.",
                nameof(definition));
        }

        lock (_lock)
        {
            if (!_prompts.TryGetValue(definition.Name, out var versions))
            {
                versions = new SortedDictionary<Version, PromptDefinition>();
                _prompts.Add(definition.Name, versions);
            }

            if (versions.ContainsKey(version))
            {
                throw new InvalidOperationException(
                    $"Prompt '{definition.Name}' version '{definition.Version}' already exists.");
            }

            versions.Add(version, definition);
        }
    }

    public PromptDefinition Get(string name, string version)
    {
        if (!Version.TryParse(version, out var parsedVersion))
        {
            throw new ArgumentException(
                $"Invalid prompt version: '{version}'.",
                nameof(version));
        }

        lock (_lock)
        {
            if (_prompts.TryGetValue(name, out var versions) &&
                versions.TryGetValue(parsedVersion, out var definition))
            {
                return definition;
            }
        }

        throw new KeyNotFoundException(
            $"Prompt '{name}' version '{version}' was not found.");
    }

    public PromptDefinition GetLatest(string name)
    {
        lock (_lock)
        {
            if (_prompts.TryGetValue(name, out var versions) &&
                versions.Count > 0)
            {
                return versions.Last().Value;
            }
        }

        throw new KeyNotFoundException(
            $"No versions found for prompt '{name}'.");
    }

    public IReadOnlyCollection<PromptDefinition> GetAll()
    {
        lock (_lock)
        {
            return _prompts.Values
                .SelectMany(versions => versions.Values)
                .ToArray();
        }
    }
}
