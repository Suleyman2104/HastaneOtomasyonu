using HospitalAutomation.Entities;

namespace HospitalAutomation.DataAccess.Repositories.Abstract;

/// <summary>Doktorlara özel sorgular. Listelenen doktorlar bölümleriyle birlikte gelir.</summary>
public interface IDoctorRepository : IRepository<Doctor>
{
    Task<IReadOnlyList<Doctor>> GetByDepartmentAsync(int departmentId, CancellationToken cancellationToken = default);
}
