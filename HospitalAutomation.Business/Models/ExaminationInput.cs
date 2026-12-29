namespace HospitalAutomation.Business.Models;

/// <summary>Muayene ekranından gelen bilgiler.</summary>
public sealed record ExaminationInput
{
    public string Diagnosis { get; init; } = string.Empty;

    public string DoctorNotes { get; init; } = string.Empty;

    public string? TreatmentPlan { get; init; }

    public string? PatientSummary { get; init; }

    public IReadOnlyList<PrescriptionInput> Prescriptions { get; init; } = [];
}

/// <summary>Reçetedeki bir ilaç satırı.</summary>
public sealed record PrescriptionInput
{
    /// <summary>Kayıtlı bir ilaç düzenleniyorsa kimliği, yeni ekleniyorsa <c>null</c>.</summary>
    public int? Id { get; init; }

    public string MedicationName { get; init; } = string.Empty;

    public string Dosage { get; init; } = string.Empty;

    public string Frequency { get; init; } = string.Empty;

    public int DurationDays { get; init; }

    public string? Instructions { get; init; }
}
