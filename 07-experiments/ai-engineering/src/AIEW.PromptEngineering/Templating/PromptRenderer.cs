using System.Text.RegularExpressions;
using AIEW.PromptEngineering.Models;
using AIEW.PromptEngineering.Validation;

namespace AIEW.PromptEngineering.Templating;

public sealed class PromptRenderer
{
    private static readonly Regex VariablePattern =
        new(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}",
            RegexOptions.Compiled);

    private readonly PromptValidator _validator;

    public PromptRenderer(PromptValidator? validator = null)
    {
        _validator = validator ?? new PromptValidator();
    }

    public IReadOnlyList<PromptMessage> Render(
        PromptDefinition definition,
        IReadOnlyDictionary<string, string?> values)
    {
        ArgumentNullException.ThrowIfNull(definition);
        ArgumentNullException.ThrowIfNull(values);

        // Validate the prompt definition first.
        var validation = _validator.Validate(definition);

        if (!validation.IsValid)
        {
            throw new InvalidOperationException(
                $"Invalid prompt definition: {string.Join("; ", validation.Errors)}");
        }

        // Normalize input keys for case-insensitive matching.
        var inputValues = new Dictionary<string, string?>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var item in values)
        {
            if (!inputValues.TryAdd(item.Key, item.Value))
            {
                throw new ArgumentException(
                    $"Duplicate input variable: '{item.Key}'.",
                    nameof(values));
            }
        }

        var definedVariables = definition.Variables
            .ToDictionary(v => v.Name, StringComparer.OrdinalIgnoreCase);

        // Reject unexpected input variables.
        foreach (var key in inputValues.Keys)
        {
            if (!definedVariables.ContainsKey(key))
            {
                throw new ArgumentException(
                    $"Unknown prompt variable: '{key}'.",
                    nameof(values));
            }
        }

        // Resolve variable values.
        var resolvedValues = new Dictionary<string, string?>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var variable in definition.Variables)
        {
            if (inputValues.TryGetValue(variable.Name, out var value)
                && value is not null)
            {
                resolvedValues[variable.Name] = value;
                continue;
            }

            if (variable.IsRequired)
            {
                throw new InvalidOperationException(
                    $"Required prompt variable '{variable.Name}' was not provided.");
            }

            resolvedValues[variable.Name] = variable.DefaultValue ?? string.Empty;
        }

        // Render every message while preserving its role.
        var renderedMessages = definition.Messages
            .Select(message =>
                new PromptMessage(
                    message.Role,
                    VariablePattern.Replace(
                        message.Content,
                        match =>
                        {
                            var name = match.Groups["name"].Value;
                            return resolvedValues[name] ?? string.Empty;
                        })))
            .ToList();

        return renderedMessages.AsReadOnly();
    }
}
