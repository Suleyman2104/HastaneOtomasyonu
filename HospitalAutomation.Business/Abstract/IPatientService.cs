using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

public interface IPatientService : ICrudService<Patient, PatientInput>
{
    /// <summary>Ad soyad, kimlik numarası veya telefona göre arar. Metin boşsa tüm aktif hastalar gelir.</summary>
    Task<OperationResult<IReadOnlyList<Patient>>> SearchAsync(
        string? text, CancellationToken cancellationToken = default);

    /// <summary>Hastanın randevularını muayene ve reçeteleriyle, yeniden eskiye doğru getirir.</summary>
    Task<OperationResult<IReadOnlyList<Appointment>>> GetHistoryAsync(
        int patientId, CancellationToken cancellationToken = default);
}
