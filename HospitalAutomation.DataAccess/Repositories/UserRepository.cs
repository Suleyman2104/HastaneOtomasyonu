using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Repositories;

public sealed class UserRepository : EfRepository<User>, IUserRepository
{
    public UserRepository(AppDbContext context) : base(context)
    {
    }

    protected override IQueryable<User> ListQuery => base.ListQuery.Include(user => user.Doctor);

    public Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default) =>
        Entities
            .Include(user => user.Doctor)
            .SingleOrDefaultAsync(user => user.Username == username, cancellationToken);
}
