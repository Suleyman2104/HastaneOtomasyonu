using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Repositories;

public sealed class PatientRepository : EfRepository<Patient>, IPatientRepository
{
    public PatientRepository(AppDbContext context) : base(context)
    {
    }

    public Task<Patient?> GetByIdentityNumberAsync(
        string identityNumber, CancellationToken cancellationToken = default) =>
        Entities.SingleOrDefaultAsync(patient => patient.IdentityNumber == identityNumber, cancellationToken);

    public async Task<IReadOnlyList<Patient>> SearchAsync(
        string text, CancellationToken cancellationToken = default)
    {
        string term = text.Trim();

        return await ListQuery
            .Where(patient => patient.IsActive)
            .Where(patient => (patient.FirstName + " " + patient.LastName).Contains(term)
                              || patient.IdentityNumber.StartsWith(term)
                              || patient.Phone.Contains(term))
            .OrderBy(patient => patient.LastName)
            .ThenBy(patient => patient.FirstName)
            .ToListAsync(cancellationToken);
    }
}
