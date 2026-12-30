using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

/// <summary>
/// Hasta, doktor, bölüm ve kullanıcı ekranlarının ortak ekleme, düzenleme, silme ve geri getirme akışı.
/// Alt sınıflar yalnızca sütunları ve düzenleme penceresini belirler.
/// </summary>
public abstract class CrudModule<TService, TEntity, TInput> : ListModule<TEntity>
    where TService : class, ICrudService<TEntity, TInput>
    where TEntity : BaseEntity
{
    private readonly CheckEdit _showInactive = new() { Text = "Pasif kayıtları da göster", Width = 200 };

    protected CrudModule(ServiceRunner services) : base(services)
    {
        FilterPanel.Controls.Add(_showInactive);
        _showInactive.CheckedChanged += async (_, _) => await RefreshAsync();

        AddActions("Kayıt",
            new ModuleAction("Yeni", Icons.Add, () => OpenDialogAsync(null)) { Shortcut = Keys.Control | Keys.N },
            new ModuleAction("Düzenle", Icons.Edit, () => OpenDialogAsync(SelectedRow))
            {
                Shortcut = Keys.Control | Keys.E,
                CanExecute = () => HasActiveSelection
            },
            new ModuleAction("Sil", Icons.Delete, DeleteAsync) { CanExecute = () => HasActiveSelection },
            new ModuleAction("Geri Getir", Icons.Undo, RestoreAsync)
            {
                CanExecute = () => SelectedRow is { IsActive: false }
            });
    }

    protected int ActiveCount => Grid.Rows.Count(entity => entity.IsActive);

    protected bool HasActiveSelection => SelectedRow is { IsActive: true };

    protected abstract CrudDialog<TService, TEntity, TInput> CreateDialog(TEntity? entity);

    protected override Task<OperationResult<IReadOnlyList<TEntity>>> LoadRowsAsync()
    {
        bool includeInactive = _showInactive.Checked;
        return Services.RunAsync((TService service) => service.GetAllAsync(includeInactive));
    }

    protected override Task OnRowActivatedAsync() =>
        HasActiveSelection ? OpenDialogAsync(SelectedRow) : Task.CompletedTask;

    protected void AddStatusColumn() =>
        Grid.AddBadgeColumn("Kayıt", entity => entity.IsActive ? "Aktif" : "Pasif", Badge.For, 70);

    private async Task OpenDialogAsync(TEntity? entity)
    {
        using CrudDialog<TService, TEntity, TInput> dialog = CreateDialog(entity);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await ReloadAsync(dialog.SavedId);
        }
    }

    private async Task DeleteAsync()
    {
        if (SelectedRow is not { } entity ||
            !Messages.Confirm(this, $"\"{entity.DisplayName}\" kaydını silmek istediğinize emin misiniz?"))
        {
            return;
        }

        OperationResult<DeleteOutcome> result =
            await Services.RunAsync((TService service) => service.DeleteAsync(entity.Id));

        if (await CompleteAsync(result) && result.Value == DeleteOutcome.Deactivated)
        {
            Messages.ShowInfo(this,
                $"\"{entity.DisplayName}\" geçmiş kayıtlarda kullanıldığı için tamamen silinmedi, pasife alındı. " +
                "Pasif kayıtları göstererek geri getirebilirsiniz.");
        }
    }

    private async Task RestoreAsync()
    {
        if (SelectedRow is { } entity)
        {
            await CompleteAsync(
                await Services.RunAsync((TService service) => service.RestoreAsync(entity.Id)), entity.Id);
        }
    }
}
