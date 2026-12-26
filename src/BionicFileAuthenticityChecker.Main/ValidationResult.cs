namespace BionicFileAuthenticityChecker.Main;

using System.Collections.Immutable;

public readonly record struct ValidationResult(bool IsValid, IImmutableList<string>? ErrorMessages = null)
{
    public static ValidationResult ValidResult => new ValidationResult(true);
}
