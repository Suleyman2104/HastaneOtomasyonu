namespace HospitalAutomation.DataAccess.Seeding;

/// <summary>Örnek randevuları doldurmak için kullanılan hayali muayene senaryosu.</summary>
internal sealed record ClinicalCase(
    string Complaint,
    string Diagnosis,
    string DoctorNotes,
    string TreatmentPlan,
    params SampleMedication[] Medications);

internal sealed record SampleMedication(
    string Name, string Dosage, string Frequency, int DurationDays, string? Instructions = null);
