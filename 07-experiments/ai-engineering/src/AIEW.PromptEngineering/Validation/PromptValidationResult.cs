namespace AIEW.PromptEngineering.Validation;

public sealed class PromptValidationResult
{
    public bool IsValid => Errors.Count == 0;

    public IReadOnlyList<string> Errors { get; }

    internal PromptValidationResult(IEnumerable<string> errors)
    {
        Errors = Array.AsReadOnly(errors.ToArray());
    }
}
