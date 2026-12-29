using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

/// <summary>Muayene kaydı ve reçete işlemleri. Kayıtlara randevuları üzerinden erişilir.</summary>
public interface IExaminationService
{
    /// <summary>Muayeneyi reçetesiyle birlikte kaydeder ve randevuyu tamamlar.</summary>
    Task<OperationResult<MedicalRecord>> CompleteAsync(
        int appointmentId, ExaminationInput input, CancellationToken cancellationToken = default);

    /// <summary>Muayeneyi günceller. Reçete listesinde yer almayan eski ilaçlar silinir.</summary>
    Task<OperationResult<MedicalRecord>> UpdateAsync(
        int appointmentId, ExaminationInput input, CancellationToken cancellationToken = default);

    /// <summary>Muayene kaydını reçetesiyle birlikte siler; randevu yeniden planlanmış duruma döner.</summary>
    Task<OperationResult> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default);
}
