using DevExpress.Utils;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Reports;

/// <summary>Seçilen dönemin randevu istatistikleri: günlük grafik, durum ve bölüm dağılımı.</summary>
public sealed class StatisticsReport : HospitalReport
{
    public StatisticsReport(DashboardSummary summary, DateTime from, DateTime to) : base("İstatistik Raporu")
    {
        int total = summary.AppointmentsByStatus.Values.Sum();
        AddInfo(
            ("Dönem", $"{from:dd.MM.yyyy} - {to:dd.MM.yyyy}"),
            ("Dönemdeki randevu", total.ToString("N0")),
            ("Kayıtlı hasta", summary.PatientCount.ToString("N0")),
            ("Görevli doktor", summary.DoctorCount.ToString("N0")),
            ("Bugünkü randevu", summary.TodayAppointmentCount.ToString("N0")),
            ("Bekleyen randevu", summary.UpcomingAppointmentCount.ToString("N0")));

        AddToHeader(CreateDailyChart(summary), 14F);

        AddShareTable("Randevu durumları", "Durum",
            summary.AppointmentsByStatus.OrderBy(pair => pair.Key)
                .Select(pair => ShareRow.Create(pair.Key.GetDisplayName(), pair.Value, total)));
        AddShareTable("Bölümlere göre randevu", "Bölüm",
            summary.AppointmentsByDepartment.OrderByDescending(pair => pair.Value)
                .Select(pair => ShareRow.Create(pair.Key, pair.Value, total)));
    }

    private static XRChart CreateDailyChart(DashboardSummary summary)
    {
        var chart = new XRChart { SizeF = new SizeF(ContentWidth, 230F), Borders = BorderSide.None };
        chart.Legend.Visibility = DefaultBoolean.False;
        chart.Titles.Add(new ChartTitle
        {
            Text = "Günlük randevu sayısı",
            Alignment = StringAlignment.Near,
            DXFont = new DevExpress.Drawing.DXFont("Segoe UI", 11F)
        });

        ChartBuilder.AddDailySeries(chart.Series, summary.AppointmentsByDay);
        ChartBuilder.StyleDailyDiagram(chart.Diagram, summary.AppointmentsByDay.Values.DefaultIfEmpty().Max());
        return chart;
    }

    private void AddShareTable(string title, string nameCaption, IEnumerable<ShareRow> rows) =>
        AddTable(title, rows.ToList(),
            new ReportColumn(nameCaption, nameof(ShareRow.Name), 3),
            new ReportColumn("Randevu", nameof(ShareRow.Count), 1),
            new ReportColumn("Pay", nameof(ShareRow.Share), 1));

    public sealed record ShareRow(string Name, string Count, string Share)
    {
        public static ShareRow Create(string name, int count, int total) =>
            new(name, count.ToString("N0"), (total == 0 ? 0D : (double)count / total).ToString("P1"));
    }
}
