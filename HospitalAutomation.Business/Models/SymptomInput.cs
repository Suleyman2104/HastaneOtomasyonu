using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Models;

/// <summary>Bölüm önerisi için girilen bilgiler. Hastanın kimliğini belirten alan bilerek bulunmaz.</summary>
public sealed record SymptomInput
{
    public string Complaint { get; init; } = string.Empty;

    public int? Age { get; init; }

    public Gender Gender { get; init; } = Gender.Unspecified;
}
