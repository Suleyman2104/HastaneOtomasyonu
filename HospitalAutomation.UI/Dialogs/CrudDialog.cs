using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Kayıt ekleme ve düzenlemede ortak pencere. Kayıt verilmezse ekleme, verilirse düzenleme yapar.</summary>
public abstract class CrudDialog<TService, TEntity, TInput>(
    ServiceRunner services, ModuleTheme theme, string entityName, TEntity? entity, Size size)
    : EditDialog(services, theme, entity is null ? $"Yeni {entityName}" : $"{entityName} Düzenle", size)
    where TService : class, ICrudService<TEntity, TInput>
    where TEntity : BaseEntity
{
    /// <summary>Kaydedilen kaydın kimliği; liste yenilenince bu kayıt seçilir.</summary>
    public int? SavedId { get; private set; }

    protected TEntity? Entity { get; } = entity;

    protected abstract TInput ReadInput();

    protected sealed override async Task<OperationResult> SaveAsync()
    {
        TInput input = ReadInput();
        OperationResult<TEntity> result = await Services.RunAsync((TService service) => Entity is null
            ? service.CreateAsync(input)
            : service.UpdateAsync(Entity.Id, input));

        if (result.IsSuccess)
        {
            SavedId = result.Value.Id;
        }

        return result;
    }
}
