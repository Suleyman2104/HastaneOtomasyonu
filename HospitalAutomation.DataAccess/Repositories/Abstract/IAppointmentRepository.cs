using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.DataAccess.Repositories.Abstract;

/// <summary>Randevulara özel sorgular. Listelenen randevular hasta, doktor ve bölüm bilgisiyle gelir.</summary>
public interface IAppointmentRepository : IRepository<Appointment>
{
    /// <summary>Randevuyu muayene kaydı ve reçetesiyle birlikte, değiştirilebilir şekilde getirir.</summary>
    Task<Appointment?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default);

    /// <param name="from">Aralığın başlangıcı (dahil).</param>
    /// <param name="to">Aralığın sonu (hariç).</param>
    /// <param name="doctorId">Verilirse yalnızca bu doktorun randevuları gelir.</param>
    /// <param name="cancellationToken">İptal bildirimi.</param>
    Task<IReadOnlyList<Appointment>> GetByDateRangeAsync(
        DateTime from, DateTime to, int? doctorId = null, CancellationToken cancellationToken = default);

    /// <summary>Hastanın tüm randevularını muayene ve reçeteleriyle, yeniden eskiye doğru getirir.</summary>
    Task<IReadOnlyList<Appointment>> GetPatientHistoryAsync(
        int patientId, CancellationToken cancellationToken = default);

    /// <summary>Doktorun, verilen saatle çakışan bir randevusu olup olmadığını bildirir.</summary>
    /// <param name="doctorId">Doktorun kimliği.</param>
    /// <param name="start">İstenen başlangıç saati.</param>
    /// <param name="duration">Bir randevunun süresi.</param>
    /// <param name="excludedAppointmentId">Ertelenen randevunun kendisiyle çakışmaması için kimliği.</param>
    /// <param name="cancellationToken">İptal bildirimi.</param>
    Task<bool> HasDoctorConflictAsync(
        int doctorId, DateTime start, TimeSpan duration, int? excludedAppointmentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>Hastanın, verilen saatle çakışan bir randevusu olup olmadığını bildirir.</summary>
    /// <inheritdoc cref="HasDoctorConflictAsync"/>
    Task<bool> HasPatientConflictAsync(
        int patientId, DateTime start, TimeSpan duration, int? excludedAppointmentId = null,
        CancellationToken cancellationToken = default);

    /// <summary>Aralıktaki randevuları (başlangıç dahil, son hariç) bölüm adına göre sayar.</summary>
    Task<IReadOnlyDictionary<string, int>> CountByDepartmentAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default);

    /// <summary>Aralıktaki randevuları (başlangıç dahil, son hariç) duruma göre sayar.</summary>
    Task<IReadOnlyDictionary<AppointmentStatus, int>> CountByStatusAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default);

    /// <summary>Aralıktaki randevuları (başlangıç dahil, son hariç) güne göre sayar. Randevusuz günler yer almaz.</summary>
    Task<IReadOnlyDictionary<DateTime, int>> CountByDayAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default);
}
