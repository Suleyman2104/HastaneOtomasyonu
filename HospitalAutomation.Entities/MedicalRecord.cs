using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>
/// Bir randevunun muayene kaydı. Yalnızca <see cref="Appointment.CompleteExamination"/> ile
/// oluşturulur; böylece randevusuz muayene kaydı var olamaz.
/// </summary>
public class MedicalRecord : BaseEntity
{
    private readonly List<Prescription> _prescriptions = [];
    private string _diagnosis = string.Empty;
    private string _doctorNotes = string.Empty;
    private string? _treatmentPlan;
    private string? _patientSummary;

    private MedicalRecord()
    {
    }

    internal MedicalRecord(string diagnosis, string doctorNotes, string? treatmentPlan)
    {
        Diagnosis = diagnosis;
        DoctorNotes = doctorNotes;
        TreatmentPlan = treatmentPlan;
    }

    public int AppointmentId { get; private set; }

    /// <summary>Tanı.</summary>
    public string Diagnosis
    {
        get => _diagnosis;
        set => _diagnosis = Guard.RequiredText(value, "Tanı", EntityLimits.DiagnosisMax);
    }

    /// <summary>Doktorun kısa muayene notları.</summary>
    public string DoctorNotes
    {
        get => _doctorNotes;
        set => _doctorNotes = Guard.RequiredText(value, "Doktor notu", EntityLimits.DoctorNotesMax);
    }

    public string? TreatmentPlan
    {
        get => _treatmentPlan;
        set => _treatmentPlan = Guard.OptionalText(value, "Tedavi planı", EntityLimits.TreatmentPlanMax);
    }

    /// <summary>Doktor notlarından yapay zekâ ile üretilen, hastaya yönelik bilgilendirme metni.</summary>
    public string? PatientSummary
    {
        get => _patientSummary;
        set => _patientSummary = Guard.OptionalText(value, "Hasta özeti", EntityLimits.PatientSummaryMax);
    }

    public Appointment? Appointment { get; private set; }

    public IReadOnlyCollection<Prescription> Prescriptions => _prescriptions;

    public override string DisplayName => Diagnosis;

    public Prescription AddPrescription(
        string medicationName, string dosage, string frequency, int durationDays, string? instructions = null)
    {
        var prescription = new Prescription(medicationName, dosage, frequency, durationDays, instructions);
        _prescriptions.Add(prescription);
        return prescription;
    }

    /// <returns>İlaç bu muayeneye aitse ve kaldırıldıysa <c>true</c>.</returns>
    public bool RemovePrescription(Prescription prescription) => _prescriptions.Remove(prescription);
}
