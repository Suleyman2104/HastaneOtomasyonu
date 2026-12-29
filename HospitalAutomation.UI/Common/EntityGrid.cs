using DevExpress.Drawing;
using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using DevExpress.XtraGrid.Views.Grid;
using DevExpress.XtraPrinting;
using HospitalAutomation.Entities.Common;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// Kayıt listesi. Sütunlar metin yerine lambda ile tanımlanır; böylece yanlış yazılan bir alan adı
/// çalışma anında değil derlemede yakalanır.
/// </summary>
public sealed class EntityGrid<TRow> : GridControl where TRow : BaseEntity
{
    private readonly Dictionary<GridColumn, Func<TRow, object?>> _columnValues = [];

    public EntityGrid()
    {
        View = new GridView(this);
        MainView = View;
        Dock = DockStyle.Fill;

        View.OptionsBehavior.AutoPopulateColumns = false;
        View.OptionsBehavior.Editable = false;
        View.OptionsView.ShowGroupPanel = false;
        View.OptionsView.ShowIndicator = false;
        View.OptionsView.EnableAppearanceEvenRow = true;
        View.OptionsSelection.EnableAppearanceFocusedCell = false;
        View.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        View.OptionsFind.AlwaysVisible = true;
        View.OptionsFind.ShowCloseButton = false;
        View.OptionsPrint.AutoWidth = true;

        View.CustomUnboundColumnData += OnColumnValueNeeded;
        View.FocusedRowObjectChanged += (_, _) => SelectionChanged?.Invoke(this, EventArgs.Empty);
        View.RowStyle += OnRowStyle;
        View.DoubleClick += OnDoubleClick;
        View.KeyDown += OnKeyDown;
    }

    /// <summary>Seçili satır değişti.</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>Bir satıra çift tıklandı veya Enter'a basıldı.</summary>
    public event EventHandler? RowActivated;

    public GridView View { get; }

    public TRow? SelectedRow => View.GetFocusedRow() as TRow;

    public GridColumn AddColumn<TValue>(string caption, Func<TRow, TValue> value, int width, string? format = null)
    {
        var column = new GridColumn
        {
            Caption = caption,
            FieldName = $"Column{_columnValues.Count}",
            UnboundDataType = Nullable.GetUnderlyingType(typeof(TValue)) ?? typeof(TValue),
            Width = width,
            Visible = true,
            VisibleIndex = _columnValues.Count
        };

        if (format is not null)
        {
            column.DisplayFormat.FormatType = FormatType.Custom;
            column.DisplayFormat.FormatString = format;
        }

        _columnValues.Add(column, row => value(row));
        View.Columns.Add(column);
        return column;
    }

    /// <summary>Listeyi yeniler. Verilen kayıt, yoksa önceden seçili olan kayıt seçili kalır.</summary>
    public void SetRows(IReadOnlyList<TRow> rows, int? selectedId = null)
    {
        selectedId ??= SelectedRow?.Id;
        DataSource = rows;

        int index = rows.ToList().FindIndex(row => row.Id == selectedId);
        if (index >= 0)
        {
            View.FocusedRowHandle = View.GetRowHandle(index);
        }

        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Listenin başlıklı ve sayfa numaralı yazdırma belgesini hazırlar.</summary>
    public PrintableComponentLink CreatePrintLink(string title)
    {
        var font = new DXFont("Segoe UI", 9F);
        return new PrintableComponentLink(new PrintingSystem())
        {
            Component = this,
            PaperKind = DevExpress.Drawing.Printing.DXPaperKind.A4,
            Landscape = true,
            Margins = new DXMargins(50, 50, 70, 60),
            PageHeaderFooter = new PageHeaderFooter(
                new PageHeaderArea(
                    [$"Hastane Otomasyonu - {title}", string.Empty, $"{DateTime.Now:dd.MM.yyyy HH:mm}"],
                    font, BrickAlignment.Center),
                new PageFooterArea([string.Empty, string.Empty, "Sayfa [Page # of Pages #]"], font, BrickAlignment.Near))
        };
    }

    public void ShowPrintPreview(string title)
    {
        using PrintableComponentLink link = CreatePrintLink(title);
        link.ShowRibbonPreviewDialog(UserLookAndFeel.Default);
    }

    private void OnColumnValueNeeded(object sender, CustomColumnDataEventArgs e)
    {
        if (e.IsGetData && e.Row is TRow row)
        {
            e.Value = _columnValues[e.Column](row);
        }
    }

    /// <summary>Pasif kayıtlar soluk görünür.</summary>
    private void OnRowStyle(object sender, RowStyleEventArgs e)
    {
        if (View.GetRow(e.RowHandle) is TRow { IsActive: false })
        {
            e.Appearance.ForeColor = DXSkinColors.ForeColors.DisabledText;
        }
    }

    private void OnDoubleClick(object? sender, EventArgs e)
    {
        if (View.CalcHitInfo(PointToClient(MousePosition)).InRow)
        {
            ActivateSelectedRow();
        }
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.Handled = true;
            ActivateSelectedRow();
        }
    }

    private void ActivateSelectedRow()
    {
        if (SelectedRow is not null)
        {
            RowActivated?.Invoke(this, EventArgs.Empty);
        }
    }
}
