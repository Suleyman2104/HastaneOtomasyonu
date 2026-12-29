using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Exceptions;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>
/// Bir hastanın bir doktordan aldığı randevu. Durum dışarıdan atanamaz;
/// yalnızca aşağıdaki metotlarla ve izin verilen geçişlerle değişir.
/// </summary>
public class Appointment : BaseEntity
{
    private int _patientId;
    private int _doctorId;
    private DateTime _appointmentDate;
    private string? _complaint;

    private Appointment()
    {
    }

    public Appointment(int patientId, int doctorId, DateTime appointmentDate, string? complaint = null)
    {
        PatientId = patientId;
        DoctorId = doctorId;
        AppointmentDate = appointmentDate;
        Complaint = complaint;
    }

    public int PatientId
    {
        get => _patientId;
        private set => _patientId = Guard.RequiredReference(value, "Hasta");
    }

    public int DoctorId
    {
        get => _doctorId;
        private set => _doctorId = Guard.RequiredReference(value, "Doktor");
    }

    /// <summary>
    /// Randevu tarihi ve saati. Geçmişe randevu verilmemesi ve doktorun müsaitliği
    /// iş katmanında denetlenir; geçmiş kayıtlar da bu sınıfla temsil edildiği için burada engellenmez.
    /// </summary>
    public DateTime AppointmentDate
    {
        get => _appointmentDate;
        private set => _appointmentDate = ValidateDate(value);
    }

    public AppointmentStatus Status { get; private set; } = AppointmentStatus.Scheduled;

    /// <summary>Hastanın şikâyeti.</summary>
    public string? Complaint
    {
        get => _complaint;
        set => _complaint = Guard.OptionalText(value, "Şikâyet", EntityLimits.ComplaintMax);
    }

    public Patient? Patient { get; private set; }

    public Doctor? Doctor { get; private set; }

    public MedicalRecord? MedicalRecord { get; private set; }

    public override string DisplayName =>
        $"{AppointmentDate:dd.MM.yyyy HH:mm} - {Patient?.DisplayName ?? $"Hasta #{PatientId}"}";

    /// <summary>Planlanmış randevunun tarihini ve istenirse doktorunu değiştirir.</summary>
    public void Reschedule(DateTime newDate, int? newDoctorId = null)
    {
        EnsureScheduled("ertelenemez");

        // İkisi de geçerliyse atanır; hata durumunda randevu yarım güncellenmiş kalmaz.
        DateTime validDate = ValidateDate(newDate);
        DoctorId = newDoctorId ?? DoctorId;
        AppointmentDate = validDate;
    }

    public void Cancel()
    {
        EnsureScheduled("iptal edilemez");
        Status = AppointmentStatus.Cancelled;
    }

    public void MarkAsNoShow()
    {
        EnsureScheduled("\"gelmedi\" olarak işaretlenemez");
        Status = AppointmentStatus.NoShow;
    }

    /// <summary>Muayene kaydını oluşturur ve randevuyu tamamlar. Her randevunun tek bir muayene kaydı olur.</summary>
    public MedicalRecord CompleteExamination(string diagnosis, string doctorNotes, string? treatmentPlan = null)
    {
        EnsureScheduled("tamamlanamaz");

        MedicalRecord = new MedicalRecord(diagnosis, doctorNotes, treatmentPlan);
        Status = AppointmentStatus.Completed;
        return MedicalRecord;
    }

    /// <summary>Hatalı girilen muayene kaydını kaldırır ve randevuyu yeniden planlanmış duruma getirir.</summary>
    public void RemoveMedicalRecord()
    {
        if (Status != AppointmentStatus.Completed)
        {
            throw new InvalidEntityStateException("Bu randevuya ait bir muayene kaydı bulunmuyor.");
        }

        MedicalRecord = null;
        Status = AppointmentStatus.Scheduled;
    }

    private static DateTime ValidateDate(DateTime value) => value != default
        ? value
        : throw new EntityValidationException(nameof(AppointmentDate), "Randevu tarihi seçilmelidir.");

    private void EnsureScheduled(string action)
    {
        if (Status != AppointmentStatus.Scheduled)
        {
            throw new InvalidEntityStateException(
                $"Durumu \"{Status.GetDisplayName()}\" olan randevu {action}.");
        }
    }
}
