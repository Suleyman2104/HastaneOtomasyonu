using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Models;

/// <summary>Hasta formundan gelen bilgiler.</summary>
public sealed record PatientInput : PersonInput
{
    /// <summary>Tarih kutusu boş bırakılabildiği için <c>null</c> olabilir; bu durum kayıt sırasında reddedilir.</summary>
    public DateTime? BirthDate { get; init; }

    public Gender Gender { get; init; } = Gender.Unspecified;

    public BloodType BloodType { get; init; } = BloodType.Unknown;

    public string? Address { get; init; }
}
