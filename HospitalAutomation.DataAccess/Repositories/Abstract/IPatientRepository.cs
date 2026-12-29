using HospitalAutomation.Entities;

namespace HospitalAutomation.DataAccess.Repositories.Abstract;

/// <summary>Hastalara özel sorgular.</summary>
public interface IPatientRepository : IRepository<Patient>
{
    /// <summary>Pasif hastalar dahil, kimlik numarasına göre arar.</summary>
    Task<Patient?> GetByIdentityNumberAsync(string identityNumber, CancellationToken cancellationToken = default);

    /// <summary>Aktif hastalar içinde ad soyad, kimlik numarası veya telefona göre arar.</summary>
    Task<IReadOnlyList<Patient>> SearchAsync(string text, CancellationToken cancellationToken = default);
}
