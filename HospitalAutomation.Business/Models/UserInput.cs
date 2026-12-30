using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Models;

/// <summary>Kullanıcı formundan gelen bilgiler.</summary>
public sealed record UserInput
{
    public string Username { get; init; } = string.Empty;

    public string FullName { get; init; } = string.Empty;

    public UserRole Role { get; init; } = UserRole.Receptionist;

    /// <summary>Yalnızca doktor hesaplarında gereklidir.</summary>
    public int? DoctorId { get; init; }

    /// <summary>Düzenlemede boş bırakılırsa mevcut parola değişmez.</summary>
    public string? Password { get; init; }

    public string? PasswordConfirmation { get; init; }

    // Record'ların hazır ToString metodu tüm alanları yazar; parola günlüklere bu yolla sızmasın.
    public override string ToString() => $"{nameof(UserInput)} {{ {Username}, {Role} }}";
}
