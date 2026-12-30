using HospitalAutomation.Business.Exceptions;

namespace HospitalAutomation.Business.Security;

/// <summary>Yeni belirlenen parolaların kuralları.</summary>
public static class PasswordPolicy
{
    public const int MinLength = 8;
    public const int MaxLength = 64;

    public static string Description => $"En az {MinLength} karakter; harf ve rakam içermelidir.";

    /// <summary>Parola kurallara uymuyorsa hatanın ait olduğu alanı da bildirerek reddeder.</summary>
    internal static void Ensure(
        string? password, string? confirmation, string passwordField, string confirmationField)
    {
        if (password is not { Length: >= MinLength and <= MaxLength }
            || !password.Any(char.IsLetter) || !password.Any(char.IsDigit))
        {
            throw new BusinessRuleException(
                $"Parola {MinLength}-{MaxLength} karakter olmalı; en az bir harf ve bir rakam içermelidir.", passwordField);
        }

        if (password != confirmation)
        {
            throw new BusinessRuleException("Parola tekrarı aynı değil.", confirmationField);
        }
    }
}
