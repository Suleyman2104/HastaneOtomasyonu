using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

public interface IAppointmentService
{
    /// <param name="from">İlk gün (dahil).</param>
    /// <param name="to">Son gün (dahil).</param>
    /// <param name="doctorId">Verilirse yalnızca bu doktorun randevuları gelir.</param>
    /// <param name="cancellationToken">İptal bildirimi.</param>
    Task<OperationResult<IReadOnlyList<Appointment>>> GetByDateRangeAsync(
        DateTime from, DateTime to, int? doctorId = null, CancellationToken cancellationToken = default);

    /// <summary>Randevuyu hasta, doktor, muayene ve reçete bilgileriyle getirir.</summary>
    Task<OperationResult<Appointment>> GetDetailsAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Doktorun o gün randevu verilebilecek saatlerini getirir.</summary>
    Task<OperationResult<IReadOnlyList<DateTime>>> GetAvailableSlotsAsync(
        int doctorId, DateTime date, CancellationToken cancellationToken = default);

    Task<OperationResult<Appointment>> CreateAsync(
        AppointmentInput input, CancellationToken cancellationToken = default);

    /// <summary>Planlanmış randevunun tarihini, doktorunu veya şikâyet bilgisini değiştirir.</summary>
    Task<OperationResult<Appointment>> UpdateAsync(
        int id, AppointmentInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> CancelAsync(int id, CancellationToken cancellationToken = default);

    Task<OperationResult> MarkAsNoShowAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Randevuyu kalıcı olarak siler. Muayene kaydı olan randevular silinemez.</summary>
    Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
