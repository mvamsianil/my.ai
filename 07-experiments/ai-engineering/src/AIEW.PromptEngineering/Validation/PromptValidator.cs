using System.Text.RegularExpressions;
using AIEW.PromptEngineering.Models;

namespace AIEW.PromptEngineering.Validation;

public sealed class PromptValidator
{
    private static readonly Regex VariablePattern =
        new(@"\{(?<name>[A-Za-z_][A-Za-z0-9_]*)\}",
            RegexOptions.Compiled);

    public PromptValidationResult Validate(PromptDefinition definition)
    {
        ArgumentNullException.ThrowIfNull(definition);

        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(definition.Name))
            errors.Add("Prompt name is required.");

        if (string.IsNullOrWhiteSpace(definition.Description))
            errors.Add("Prompt description is required.");

        if (string.IsNullOrWhiteSpace(definition.Version))
            errors.Add("Prompt version is required.");

        if (definition.Messages.Count == 0)
            errors.Add("At least one prompt message is required.");

        var variables = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var variable in definition.Variables)
        {
            if (variable is null)
            {
                errors.Add("Prompt variable cannot be null.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(variable.Name))
            {
                errors.Add("Variable name is required.");
                continue;
            }

            if (!Regex.IsMatch(
                variable.Name,
                @"^[A-Za-z_][A-Za-z0-9_]*$"))
            {
                errors.Add(
                    $"Variable '{variable.Name}' has an invalid name.");
                continue;
            }

            if (!variables.Add(variable.Name))
            {
                errors.Add(
                    $"Duplicate variable definition: '{variable.Name}'.");
            }
        }

        foreach (var message in definition.Messages)
        {
            if (message is null)
            {
                errors.Add("Prompt message cannot be null.");
                continue;
            }

            if (string.IsNullOrWhiteSpace(message.Content))
            {
                errors.Add("Prompt message content cannot be empty.");
                continue;
            }

            var matches = VariablePattern.Matches(message.Content);

            foreach (Match match in matches)
            {
                var variableName = match.Groups["name"].Value;

                if (!variables.Contains(variableName))
                {
                    errors.Add(
                        $"Undefined prompt variable: '{variableName}'.");
                }
            }
        }

        return new PromptValidationResult(errors);
    }
}
