using System.Linq.Expressions;
using HospitalAutomation.DataAccess.Exceptions;
using HospitalAutomation.Entities.Common;

namespace HospitalAutomation.DataAccess.Repositories.Abstract;

/// <summary>Tüm varlıklar için ortak veri erişim işlemleri.</summary>
/// <remarks>
/// Ekleme, güncelleme ve silme işlemleri <see cref="SaveChangesAsync"/> çağrılana kadar
/// veritabanına yazılmaz; böylece birden fazla işlem tek seferde kaydedilebilir.
/// </remarks>
public interface IRepository<TEntity> where TEntity : BaseEntity
{
    /// <summary>Kaydı, üzerinde değişiklik yapılabilecek şekilde getirir; yoksa <c>null</c> döner.</summary>
    Task<TEntity?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Listeleme amacıyla kayıtları getirir. Pasif kayıtlar yalnızca istenirse gelir.</summary>
    Task<IReadOnlyList<TEntity>> GetAllAsync(
        bool includeInactive = false, CancellationToken cancellationToken = default);

    /// <summary>Koşula uyan kayıtları listeleme amacıyla getirir.</summary>
    Task<IReadOnlyList<TEntity>> FindAsync(
        Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    Task<int> CountAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken cancellationToken = default);

    void Add(TEntity entity);

    /// <summary>
    /// Listeden alınmış bir kaydı güncellenmek üzere işaretler.
    /// <see cref="GetByIdAsync"/> ile alınan kayıtların değişiklikleri zaten izlenir.
    /// </summary>
    void Update(TEntity entity);

    /// <summary>Kaydı kalıcı olarak siler. Geçmişi korumak için <see cref="BaseEntity.Deactivate"/> kullanılmalıdır.</summary>
    void Remove(TEntity entity);

    /// <exception cref="DataAccessException">Veritabanı değişiklikleri kabul etmediğinde.</exception>
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
