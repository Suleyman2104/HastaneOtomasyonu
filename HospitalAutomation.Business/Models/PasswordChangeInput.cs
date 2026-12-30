namespace HospitalAutomation.Business.Models;

/// <summary>Kullanıcının kendi parolasını değiştirme isteği.</summary>
public sealed record PasswordChangeInput
{
    public string CurrentPassword { get; init; } = string.Empty;

    public string NewPassword { get; init; } = string.Empty;

    public string NewPasswordConfirmation { get; init; } = string.Empty;

    public override string ToString() => nameof(PasswordChangeInput);
}
