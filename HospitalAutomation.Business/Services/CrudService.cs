using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities.Common;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

/// <summary>
/// CRUD işlemlerinin ortak akışı. Adımların sırası burada sabittir;
/// varlığa özel adımları (oluşturma, kural denetimi vb.) alt sınıflar doldurur.
/// </summary>
public abstract class CrudService<TEntity, TInput> : SecuredService, ICrudService<TEntity, TInput>
    where TEntity : BaseEntity
{
    protected CrudService(IRepository<TEntity> repository, IUserSession session, ILogger logger)
        : base(session, logger)
    {
        Repository = repository;
    }

    protected IRepository<TEntity> Repository { get; }

    /// <summary>Mesajlarda kullanılan ad, ör. "Hasta kaydı".</summary>
    protected abstract string RecordName { get; }

    /// <summary>Ekleme, düzenleme ve silme için gereken yetki.</summary>
    protected abstract Permission ManagePermission { get; }

    /// <summary>Kayıtları okumak için gereken yetki. <c>null</c> ise giriş yapan herkes okuyabilir.</summary>
    protected virtual Permission? ViewPermission => null;

    public Task<OperationResult<IReadOnlyList<TEntity>>> GetAllAsync(
        bool includeInactive = false, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ViewPermission, () => Repository.GetAllAsync(includeInactive, cancellationToken));

    public Task<OperationResult<TEntity>> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ViewPermission, () => FindRequiredAsync(id, cancellationToken));

    public Task<OperationResult<TEntity>> CreateAsync(
        TInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission, async () =>
        {
            TEntity entity = CreateEntity(input);
            await CheckRulesAsync(entity, cancellationToken);

            Repository.Add(entity);
            await Repository.SaveChangesAsync(cancellationToken);
            return entity;
        });

    public Task<OperationResult<TEntity>> UpdateAsync(
        int id, TInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission, async () =>
        {
            TEntity entity = await FindRequiredAsync(id, cancellationToken);
            ApplyChanges(entity, input);
            await CheckRulesAsync(entity, cancellationToken);

            await Repository.SaveChangesAsync(cancellationToken);
            return entity;
        });

    public Task<OperationResult<DeleteOutcome>> DeleteAsync(
        int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission, async () =>
        {
            TEntity entity = await FindRequiredAsync(id, cancellationToken);
            await EnsureCanDeleteAsync(entity, cancellationToken);

            DeleteOutcome outcome;
            if (await HasHistoryAsync(entity, cancellationToken))
            {
                entity.Deactivate();
                outcome = DeleteOutcome.Deactivated;
            }
            else
            {
                Repository.Remove(entity);
                outcome = DeleteOutcome.Deleted;
            }

            await Repository.SaveChangesAsync(cancellationToken);
            return outcome;
        });

    public Task<OperationResult> RestoreAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission, async () =>
        {
            TEntity entity = await FindRequiredAsync(id, cancellationToken);
            entity.Activate();
            await CheckRulesAsync(entity, cancellationToken);

            await Repository.SaveChangesAsync(cancellationToken);
        });

    protected abstract TEntity CreateEntity(TInput input);

    protected abstract void ApplyChanges(TEntity entity, TInput input);

    /// <summary>Kaydın diğer kayıtlarla uyumunu denetler (ör. benzersizlik). Yeni kayıtlarda Id 0'dır.</summary>
    protected abstract Task CheckRulesAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Silmeye engel bir durum varsa <see cref="BusinessRuleException"/> fırlatır.</summary>
    protected abstract Task EnsureCanDeleteAsync(TEntity entity, CancellationToken cancellationToken);

    /// <summary>Kayda bağlı, korunması gereken geçmiş kayıtların olup olmadığını bildirir.</summary>
    protected abstract Task<bool> HasHistoryAsync(TEntity entity, CancellationToken cancellationToken);

    protected async Task<TEntity> FindRequiredAsync(int id, CancellationToken cancellationToken) =>
        await Repository.GetByIdAsync(id, cancellationToken) ?? throw new RecordNotFoundException(RecordName);
}
