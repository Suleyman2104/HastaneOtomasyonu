using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities.Common;

namespace HospitalAutomation.Business.Abstract;

/// <summary>Ekle, listele, güncelle ve sil işlemlerini destekleyen servislerin ortak arayüzü.</summary>
/// <typeparam name="TEntity">Yönetilen varlık.</typeparam>
/// <typeparam name="TInput">Formdan gelen bilgiler.</typeparam>
public interface ICrudService<TEntity, in TInput> where TEntity : BaseEntity
{
    Task<OperationResult<IReadOnlyList<TEntity>>> GetAllAsync(
        bool includeInactive = false, CancellationToken cancellationToken = default);

    Task<OperationResult<TEntity>> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<OperationResult<TEntity>> CreateAsync(TInput input, CancellationToken cancellationToken = default);

    Task<OperationResult<TEntity>> UpdateAsync(int id, TInput input, CancellationToken cancellationToken = default);

    /// <summary>Kaydı siler; geçmiş kayıtları varsa silmek yerine pasife alır.</summary>
    Task<OperationResult<DeleteOutcome>> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Pasife alınmış kaydı yeniden etkinleştirir.</summary>
    Task<OperationResult> RestoreAsync(int id, CancellationToken cancellationToken = default);
}
