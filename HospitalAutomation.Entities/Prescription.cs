using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>
/// Muayenede yazılan tek bir ilaç. <see cref="MedicalRecord.AddPrescription"/> ile oluşturulur.
/// </summary>
public class Prescription : BaseEntity
{
    private string _medicationName = string.Empty;
    private string _dosage = string.Empty;
    private string _frequency = string.Empty;
    private int _durationDays;
    private string? _instructions;

    private Prescription()
    {
    }

    internal Prescription(
        string medicationName, string dosage, string frequency, int durationDays, string? instructions)
    {
        MedicationName = medicationName;
        Dosage = dosage;
        Frequency = frequency;
        DurationDays = durationDays;
        Instructions = instructions;
    }

    public int MedicalRecordId { get; private set; }

    public string MedicationName
    {
        get => _medicationName;
        set => _medicationName = Guard.RequiredText(value, "İlaç adı", EntityLimits.MedicationNameMax);
    }

    /// <summary>Doz, ör. "500 mg".</summary>
    public string Dosage
    {
        get => _dosage;
        set => _dosage = Guard.RequiredText(value, "Doz", EntityLimits.DosageMax);
    }

    /// <summary>Kullanım sıklığı, ör. "Günde 2 kez, tok karnına".</summary>
    public string Frequency
    {
        get => _frequency;
        set => _frequency = Guard.RequiredText(value, "Kullanım sıklığı", EntityLimits.FrequencyMax);
    }

    public int DurationDays
    {
        get => _durationDays;
        set => _durationDays = Guard.Range(
            value, "Kullanım süresi (gün)", EntityLimits.PrescriptionDaysMin, EntityLimits.PrescriptionDaysMax);
    }

    public string? Instructions
    {
        get => _instructions;
        set => _instructions = Guard.OptionalText(value, "Ek açıklama", EntityLimits.InstructionsMax);
    }

    public MedicalRecord? MedicalRecord { get; private set; }

    public override string DisplayName => $"{MedicationName} {Dosage}";
}
