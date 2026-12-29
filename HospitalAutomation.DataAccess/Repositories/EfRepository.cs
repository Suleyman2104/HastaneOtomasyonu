using System.Linq.Expressions;
using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Exceptions;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Repositories;

/// <summary><see cref="IRepository{TEntity}"/> arayüzünün Entity Framework Core ile gerçekleştirimi.</summary>
public class EfRepository<TEntity> : IRepository<TEntity> where TEntity : BaseEntity
{
    public EfRepository(AppDbContext context)
    {
        Context = context;
    }

    protected AppDbContext Context { get; }

    protected DbSet<TEntity> Entities => Context.Set<TEntity>();

    /// <summary>
    /// Listeleme sorgularının başlangıcı. Alt sınıflar, listede gösterilecek ilişkili kayıtları
    /// eklemek için bu property'yi yeniden tanımlar.
    /// </summary>
    protected virtual IQueryable<TEntity> ListQuery => Entities.AsNoTracking();

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        await Entities.FindAsync([id], cancellationToken);

    public async Task<IReadOnlyList<TEntity>> GetAllAsync(
        bool includeInactive = false, CancellationToken cancellationToken = default) =>
        await ListQuery
            .Where(entity => includeInactive || entity.IsActive)
            .OrderBy(entity => entity.Id)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        await ListQuery
            .Where(predicate)
            .OrderBy(entity => entity.Id)
            .ToListAsync(cancellationToken);

    public Task<bool> AnyAsync(
        Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        Entities.AnyAsync(predicate, cancellationToken);

    public Task<int> CountAsync(
        Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default) =>
        Entities.CountAsync(predicate, cancellationToken);

    public void Add(TEntity entity) => Entities.Add(entity);

    public void Update(TEntity entity)
    {
        // DbSet.Update ilişkili kayıtları da değişmiş sayar; yalnızca bu kayıt işaretlenir.
        if (Context.Entry(entity).State == EntityState.Detached)
        {
            Context.Entry(entity).State = EntityState.Modified;
        }
    }

    public void Remove(TEntity entity) => Entities.Remove(entity);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await Context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException exception)
        {
            throw SaveErrorTranslator.Translate(exception);
        }
    }
}
