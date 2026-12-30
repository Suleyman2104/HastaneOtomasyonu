namespace HospitalAutomation.Entities.Validation;

/// <summary>
/// Alan uzunlukları ve sınır değerleri. Hem property doğrulaması hem de
/// veritabanı sütun tanımları bu sabitleri kullanır, böylece ikisi birbirinden sapmaz.
/// </summary>
public static class EntityLimits
{
    public const int PersonNameMin = 2;
    public const int PersonNameMax = 50;
    public const int IdentityNumberLength = 11;
    public const int PhoneLength = 11;
    public const int EmailMax = 100;
    public const int AddressMax = 250;
    public const int MaxAge = 130;

    public const int UsernameMin = 3;
    public const int UsernameMax = 30;
    public const int UserFullNameMax = 100;
    public const int PasswordHashMax = 200;

    public const int DepartmentNameMax = 100;
    public const int DepartmentDescriptionMax = 500;
    public const int RoomNumberMax = 10;

    public const int ComplaintMax = 1000;
    public const int DiagnosisMax = 300;
    public const int DoctorNotesMax = 4000;
    public const int TreatmentPlanMax = 2000;
    public const int PatientSummaryMax = 4000;

    public const int MedicationNameMax = 100;
    public const int DosageMax = 50;
    public const int FrequencyMax = 100;
    public const int InstructionsMax = 500;
    public const int PrescriptionDaysMin = 1;
    public const int PrescriptionDaysMax = 365;
}
