using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Repositories;

public sealed class DoctorRepository : EfRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(AppDbContext context) : base(context)
    {
    }

    protected override IQueryable<Doctor> ListQuery => base.ListQuery.Include(doctor => doctor.Department);

    public async Task<IReadOnlyList<Doctor>> GetByDepartmentAsync(
        int departmentId, CancellationToken cancellationToken = default) =>
        await ListQuery
            .Where(doctor => doctor.DepartmentId == departmentId && doctor.IsActive)
            .OrderBy(doctor => doctor.LastName)
            .ThenBy(doctor => doctor.FirstName)
            .ToListAsync(cancellationToken);
}
