using System.Collections;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.LookAndFeel;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;

namespace HospitalAutomation.UI.Reports;

/// <summary>Bir rapor tablosunun sütunu: başlığı, satırdaki özelliğin adı ve göreli genişliği.</summary>
public sealed record ReportColumn(string Caption, string PropertyName, double Weight);

/// <summary>
/// Tüm raporların ortak görünümü: başlık, bilgi satırları, tablolar ve sayfa numarası.
/// Alt sınıflar yalnızca kendi içeriğini ekler.
/// </summary>
public abstract class HospitalReport : XtraReport
{
    protected const float ContentWidth = 707F;

    private const string FontName = "Segoe UI";
    private static readonly Color MutedColor = Color.FromArgb(102, 102, 102);
    private static readonly Color LineColor = Color.FromArgb(205, 205, 205);

    private readonly ReportHeaderBand _header = new() { HeightF = 0F };
    private float _headerBottom;

    protected HospitalReport(string title)
    {
        DisplayName = title;
        PaperKind = DXPaperKind.A4;
        Margins = new DXMargins(60F, 60F, 50F, 50F);
        Font = new DXFont(FontName, 9.75F);

        var footer = new PageFooterBand { HeightF = 30F };
        footer.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(0F, 8F, ContentWidth, 20F),
            TextFormatString = "Sayfa {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
            ForeColor = MutedColor
        });

        Bands.AddRange([_header, new DetailBand { HeightF = 0F }, footer]);

        AddHeaderLabel("Hastane Otomasyonu", 10F, MutedColor);
        AddHeaderLabel(title, 18F, Color.Black);
        AddHeaderLabel($"Düzenlenme: {DateTime.Now:dd.MM.yyyy HH:mm}", 9F, MutedColor);
        _headerBottom += 14F;
    }

    public void ShowPreview(IWin32Window owner)
    {
        using var tool = new ReportPrintTool(this);
        tool.PreviewRibbonForm.WindowState = FormWindowState.Maximized;
        tool.ShowRibbonPreviewDialog(owner, UserLookAndFeel.Default);
    }

    /// <summary>Başlığın altına "Ad: değer" satırları ekler. Boş değerler atlanır.</summary>
    protected void AddInfo(params (string Label, string? Value)[] items)
    {
        XRTable table = CreateTable(_headerBottom);
        foreach ((string label, string? value) in items.Where(item => !string.IsNullOrWhiteSpace(item.Value)))
        {
            XRTableCell labelCell = CreateCell(label, 1D);
            labelCell.ForeColor = MutedColor;
            XRTableCell valueCell = CreateCell(value!, 4D);
            valueCell.Multiline = true;
            AddRow(table, [labelCell, valueCell]);
        }

        table.EndInit();
        table.HeightF = table.Rows.Count * 24F;
        AddToHeader(table, 14F);
    }

    /// <summary>Başlık bandına, yüksekliği verilen bir öğe ekler (ör. grafik).</summary>
    protected void AddToHeader(XRControl control, float spaceAfter)
    {
        control.LocationF = new PointF(0F, _headerBottom);
        _header.Controls.Add(control);
        _headerBottom += control.HeightF + spaceAfter;
        _header.HeightF = _headerBottom;
    }

    /// <summary>Verilen satırlardan başlıklı bir tablo ekler; tablo başlığı her sayfada yinelenir.</summary>
    protected void AddTable(string title, IList rows, params ReportColumn[] columns)
    {
        XRTable captions = CreateTable(44F);
        AddRow(captions, columns.Select(column =>
        {
            XRTableCell cell = CreateCell(column.Caption, column.Weight);
            cell.Font = new DXFont(FontName, 9.75F, DXFontStyle.Bold);
            cell.Borders = BorderSide.Bottom;
            cell.BorderColor = Color.Gray;
            return cell;
        }));
        captions.EndInit();

        var tableHeader = new GroupHeaderBand { HeightF = 68F, RepeatEveryPage = true };
        tableHeader.Controls.Add(new XRLabel
        {
            Text = title,
            BoundsF = new RectangleF(0F, 14F, ContentWidth, 26F),
            Font = new DXFont(FontName, 12F)
        });
        tableHeader.Controls.Add(captions);

        XRTable values = CreateTable(0F);
        AddRow(values, columns.Select(column =>
        {
            XRTableCell cell = CreateCell(string.Empty, column.Weight);
            cell.Multiline = true;
            cell.Borders = BorderSide.Bottom;
            cell.BorderColor = LineColor;
            cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", $"[{column.PropertyName}]"));
            return cell;
        }));
        values.EndInit();

        var detail = new DetailBand { HeightF = 24F, KeepTogether = true };
        detail.Controls.Add(values);

        var section = new DetailReportBand { DataSource = rows, Level = Bands.OfType<DetailReportBand>().Count() };
        section.Bands.AddRange([tableHeader, detail]);
        Bands.Add(section);
    }

    private static XRTable CreateTable(float top)
    {
        var table = new XRTable { BoundsF = new RectangleF(0F, top, ContentWidth, 24F) };
        table.BeginInit();
        return table;
    }

    private static XRTableCell CreateCell(string text, double weight) => new()
    {
        Text = text,
        Weight = weight,
        Padding = new PaddingInfo(3, 3, 3, 3),
        TextAlignment = TextAlignment.TopLeft
    };

    private static void AddRow(XRTable table, IEnumerable<XRTableCell> cells)
    {
        var row = new XRTableRow();
        row.Cells.AddRange(cells.ToArray());
        table.Rows.Add(row);
    }

    private void AddHeaderLabel(string text, float fontSize, Color color) =>
        AddToHeader(new XRLabel
        {
            Text = text,
            SizeF = new SizeF(ContentWidth, fontSize * 2F),
            Font = new DXFont(FontName, fontSize),
            ForeColor = color
        }, 0F);
}
