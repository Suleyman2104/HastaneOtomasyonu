using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

public sealed class DepartmentService : CrudService<Department, DepartmentInput>, IDepartmentService
{
    private readonly IDoctorRepository _doctors;

    public DepartmentService(
        IRepository<Department> departments,
        IDoctorRepository doctors,
        IUserSession session,
        ILogger<DepartmentService> logger)
        : base(departments, session, logger)
    {
        _doctors = doctors;
    }

    protected override string RecordName => "Bölüm kaydı";

    protected override Permission ManagePermission => Permission.ManageDepartments;

    protected override Department CreateEntity(DepartmentInput input) => new(input.Name, input.Description);

    protected override void ApplyChanges(Department entity, DepartmentInput input)
    {
        entity.Name = input.Name;
        entity.Description = input.Description;
    }

    protected override async Task CheckRulesAsync(Department entity, CancellationToken cancellationToken)
    {
        if (await Repository.AnyAsync(
                other => other.Name == entity.Name && other.Id != entity.Id, cancellationToken))
        {
            throw new BusinessRuleException(
                "Bu adla kayıtlı bir bölüm zaten var. Pasif kayıtları da kontrol ediniz.", nameof(entity.Name));
        }
    }

    protected override async Task EnsureCanDeleteAsync(Department entity, CancellationToken cancellationToken)
    {
        int doctorCount = await _doctors.CountAsync(
            doctor => doctor.DepartmentId == entity.Id && doctor.IsActive, cancellationToken);

        if (doctorCount > 0)
        {
            throw new BusinessRuleException(
                $"Bu bölümde görevli {doctorCount} doktor var. Önce doktorları başka bir bölüme aktarınız.");
        }
    }

    protected override Task<bool> HasHistoryAsync(Department entity, CancellationToken cancellationToken) =>
        _doctors.AnyAsync(doctor => doctor.DepartmentId == entity.Id, cancellationToken);
}
