using DevExpress.Utils;
using DevExpress.XtraCharts;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.UI.Common;

/// <summary>İstatistik ekranında ve istatistik raporunda kullanılan grafikleri aynı biçimde hazırlar.</summary>
public static class ChartBuilder
{
    private static readonly Color GridLineColor = Color.FromArgb(230, 230, 230);

    /// <summary>Günlük randevu sayılarını sütun grafik olarak ekler. Hiç randevu yoksa grafik boş bırakılır.</summary>
    public static void AddDailySeries(SeriesCollection target, IReadOnlyDictionary<DateTime, int> appointmentsByDay)
    {
        if (appointmentsByDay.Values.All(count => count == 0))
        {
            return;
        }

        Series series = CreateBarSeries(ScaleType.DateTime);
        series.CrosshairLabelPattern = "{A:dd MMMM yyyy dddd}: {V} randevu";
        series.LabelsVisibility = DefaultBoolean.False;
        foreach ((DateTime day, int count) in appointmentsByDay.OrderBy(pair => pair.Key))
        {
            series.Points.Add(new SeriesPoint(day, count));
        }

        target.Add(series);
    }

    /// <summary>Bölümleri randevu sayısına göre çoktan aza yatay çubuklarla ekler.</summary>
    public static void AddDepartmentSeries(SeriesCollection target, IReadOnlyDictionary<string, int> appointmentsByDepartment)
    {
        if (appointmentsByDepartment.Count == 0)
        {
            return;
        }

        Series series = CreateBarSeries(ScaleType.Qualitative);
        series.CrosshairLabelPattern = "{A}: {V} randevu";
        series.LabelsVisibility = DefaultBoolean.True;
        var label = (SideBySideBarSeriesLabel)series.Label;
        label.Position = BarSeriesLabelPosition.Top;
        label.LineVisibility = DefaultBoolean.False;
        label.Border.Visibility = DefaultBoolean.False;
        label.BackColor = Color.Transparent;
        label.TextColor = Color.FromArgb(25, 25, 25);

        foreach ((string department, int count) in appointmentsByDepartment.OrderByDescending(pair => pair.Value))
        {
            series.Points.Add(new SeriesPoint(department, count));
        }

        target.Add(series);
    }

    /// <summary>Randevu durumlarının dağılımını halka grafik olarak ekler. Hiç olmayan durumlar gösterilmez.</summary>
    public static void AddStatusSeries(SeriesCollection target, IReadOnlyDictionary<AppointmentStatus, int> appointmentsByStatus)
    {
        var series = new Series("Durum", ViewType.Doughnut)
        {
            ArgumentScaleType = ScaleType.Qualitative,
            LegendTextPattern = "{A}",
            ToolTipPointPattern = "{A}: {V} randevu ({VP:P0})",
            LabelsVisibility = DefaultBoolean.True
        };

        var view = (DoughnutSeriesView)series.View;
        view.HoleRadiusPercent = 62;
        view.Border.Visibility = DefaultBoolean.True;
        view.Border.Color = Color.White;
        view.Border.Thickness = 2;

        var label = (DoughnutSeriesLabel)series.Label;
        label.Position = PieSeriesLabelPosition.Outside;
        label.TextPattern = "{V} ({VP:P0})";
        label.Border.Visibility = DefaultBoolean.False;
        label.BackColor = Color.Transparent;
        label.TextColor = Color.FromArgb(25, 25, 25);
        label.ResolveOverlappingMode = ResolveOverlappingMode.Default;

        foreach ((AppointmentStatus status, int count) in appointmentsByStatus.Where(pair => pair.Value > 0).OrderBy(pair => pair.Key))
        {
            series.Points.Add(new SeriesPoint(status.GetDisplayName(), count) { Color = StatusColors.Get(status) });
        }

        target.Add(series);
    }

    public static void StyleDailyDiagram(Diagram? diagram, int maxValue)
    {
        if (diagram is not XYDiagram xy)
        {
            return;
        }

        StyleAxes(xy);
        xy.AxisX.DateTimeScaleOptions.MeasureUnit = DateTimeMeasureUnit.Day;
        xy.AxisX.Label.TextPattern = "{A:dd MMM}";

        // Eksen, seçilen dönemin dışındaki günleri göstermesin
        xy.AxisX.WholeRange.AutoSideMargins = false;
        xy.AxisX.WholeRange.SideMarginsValue = 0.5;

        // Randevu sayısı tam sayıdır; eksende 0,5 gibi ara değerler çıkmasın
        xy.AxisY.NumericScaleOptions.AutoGrid = false;
        xy.AxisY.NumericScaleOptions.GridSpacing = Math.Max(1, Math.Ceiling(maxValue / 5.0));
    }

    public static void StyleDepartmentDiagram(Diagram? diagram)
    {
        if (diagram is not XYDiagram xy)
        {
            return;
        }

        StyleAxes(xy);
        xy.Rotated = true;
        xy.AxisX.Reverse = true;

        // Yer dar olsa da hiçbir bölümün adı atlanmaz
        xy.AxisX.QualitativeScaleOptions.AutoGrid = false;
        xy.AxisX.Label.ResolveOverlappingOptions.AllowHide = false;

        // Değerler çubukların ucunda yazdığı için sayı ekseni gösterilmez
        xy.AxisY.Visibility = DefaultBoolean.False;
        xy.AxisY.GridLines.Visible = false;
    }

    private static Series CreateBarSeries(ScaleType argumentScale)
    {
        var series = new Series("Randevu", ViewType.Bar) { ArgumentScaleType = argumentScale, ShowInLegend = false };
        var view = (SideBySideBarSeriesView)series.View;
        view.Color = StatusColors.Primary;
        view.BarWidth = 0.6;
        view.Border.Visibility = DefaultBoolean.False;
        view.FillStyle.FillMode = FillMode.Solid;
        return series;
    }

    private static void StyleAxes(XYDiagram diagram)
    {
        diagram.DefaultPane.BorderVisible = false;
        diagram.AxisX.Tickmarks.Visible = false;
        diagram.AxisX.Tickmarks.MinorVisible = false;
        diagram.AxisX.Color = Color.FromArgb(200, 200, 200);
        diagram.AxisY.Tickmarks.Visible = false;
        diagram.AxisY.Tickmarks.MinorVisible = false;
        diagram.AxisY.Color = Color.Transparent;
        diagram.AxisY.Interlaced = false;
        diagram.AxisY.GridLines.Color = GridLineColor;
    }
}
