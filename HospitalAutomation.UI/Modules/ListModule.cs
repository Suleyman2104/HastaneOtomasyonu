using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using DevExpress.Utils.Layout;
using DevExpress.XtraPrinting;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Modules;

/// <summary>Kayıt listesi gösteren modüllerin ortak davranışı: yükleme, yenileme, dışa aktarma ve yazdırma.</summary>
public abstract class ListModule<TRow> : ModuleControl where TRow : BaseEntity
{
    private readonly ModuleActionGroup _listActions;
    private int _loadVersion;

    protected ListModule(ServiceRunner services) : base(services)
    {
        FilterPanel = new StackPanel
        {
            Dock = DockStyle.Top,
            Height = 40,
            LayoutDirection = StackPanelLayoutDirection.LeftToRight
        };

        Controls.Add(Grid);
        Controls.Add(FilterPanel);

        Grid.SelectionChanged += (_, _) => NotifyStateChanged();
        Grid.RowActivated += async (_, _) => await OnRowActivatedAsync();

        _listActions = new ModuleActionGroup("Liste",
        [
            new ModuleAction("Yenile", Icons.Refresh, RefreshAsync) { Shortcut = Keys.F5 },
            new ModuleAction("Excel'e Aktar", Icons.Excel, () => ExportAsync("Excel dosyası|*.xlsx", Grid.View.ExportToXlsx)),
            new ModuleAction("PDF'e Aktar", Icons.Pdf, () => ExportAsync("PDF dosyası|*.pdf", ExportToPdf)),
            new ModuleAction("Yazdır", Icons.Print, PrintAsync) { Shortcut = Keys.Control | Keys.P }
        ]);
    }

    public override IReadOnlyList<ModuleActionGroup> ActionGroups => [.. base.ActionGroups, _listActions];

    public override string StatusText => $"{Grid.View.DataRowCount} kayıt";

    protected EntityGrid<TRow> Grid { get; } = new();

    protected StackPanel FilterPanel { get; }

    protected TRow? SelectedRow => Grid.SelectedRow;

    public override Task RefreshAsync() => ReloadAsync();

    protected abstract Task<OperationResult<IReadOnlyList<TRow>>> LoadRowsAsync();

    protected virtual Task OnRowActivatedAsync() => Task.CompletedTask;

    protected async Task ReloadAsync(int? selectedId = null)
    {
        int version = ++_loadVersion;
        OperationResult<IReadOnlyList<TRow>> result = await LoadRowsAsync();

        // Beklerken yeni bir yükleme başladıysa bu sonuç eskimiştir
        if (version != _loadVersion || IsDisposed)
        {
            return;
        }

        if (result.IsSuccess)
        {
            Grid.SetRows(result.Value, selectedId);
        }
        else
        {
            Messages.ShowError(this, result.ErrorMessage);
        }
    }

    /// <summary>İşlem başarılıysa listeyi yeniler, değilse nedenini gösterir.</summary>
    protected async Task<bool> CompleteAsync(OperationResult result, int? selectedId = null)
    {
        if (!result.IsSuccess)
        {
            Messages.ShowError(this, result.ErrorMessage);
            return false;
        }

        await ReloadAsync(selectedId);
        return true;
    }

    private Task PrintAsync()
    {
        Grid.ShowPrintPreview(Title);
        return Task.CompletedTask;
    }

    private void ExportToPdf(string path)
    {
        using PrintableComponentLink link = Grid.CreatePrintLink(Title);
        link.ExportToPdf(path);
    }

    private Task ExportAsync(string filter, Action<string> export)
    {
        using var dialog = new SaveFileDialog { Filter = filter, FileName = $"{Title} {DateTime.Today:yyyy-MM-dd}" };
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return Task.CompletedTask;
        }

        try
        {
            export(dialog.FileName);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            Messages.ShowError(this, "Dosya kaydedilemedi. Dosya başka bir programda açık olabilir veya klasöre yazma izniniz yoktur.");
            return Task.CompletedTask;
        }

        if (Messages.Confirm(this, "Dosya kaydedildi. Şimdi açmak ister misiniz?"))
        {
            OpenFile(dialog.FileName);
        }

        return Task.CompletedTask;
    }

    private void OpenFile(string path)
    {
        try
        {
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }
        catch (Win32Exception)
        {
            Messages.ShowError(this, "Dosya kaydedildi ancak açılamadı. Bu dosya türünü açan bir program kurulu olmayabilir.");
        }
    }
}
