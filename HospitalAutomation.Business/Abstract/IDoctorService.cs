using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

public interface IDoctorService : ICrudService<Doctor, DoctorInput>
{
    /// <summary>Bölümün aktif doktorlarını getirir.</summary>
    Task<OperationResult<IReadOnlyList<Doctor>>> GetByDepartmentAsync(
        int departmentId, CancellationToken cancellationToken = default);
}
