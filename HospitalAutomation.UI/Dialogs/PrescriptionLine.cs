using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Muayene penceresindeki reçete tablosunun düzenlenebilir satırı.</summary>
public sealed class PrescriptionLine
{
    public const int DefaultDurationDays = 7;

    public int? Id { get; init; }

    public string? MedicationName { get; set; }

    public string? Dosage { get; set; }

    public string? Frequency { get; set; }

    public int DurationDays { get; set; } = DefaultDurationDays;

    public string? Instructions { get; set; }

    public bool IsEmpty =>
        string.IsNullOrWhiteSpace(MedicationName) && string.IsNullOrWhiteSpace(Dosage) &&
        string.IsNullOrWhiteSpace(Frequency) && string.IsNullOrWhiteSpace(Instructions);

    public static PrescriptionLine From(Prescription prescription) => new()
    {
        Id = prescription.Id,
        MedicationName = prescription.MedicationName,
        Dosage = prescription.Dosage,
        Frequency = prescription.Frequency,
        DurationDays = prescription.DurationDays,
        Instructions = prescription.Instructions
    };

    public PrescriptionInput ToInput() => new()
    {
        Id = Id,
        MedicationName = MedicationName ?? string.Empty,
        Dosage = Dosage ?? string.Empty,
        Frequency = Frequency ?? string.Empty,
        DurationDays = DurationDays,
        Instructions = Instructions
    };
}
