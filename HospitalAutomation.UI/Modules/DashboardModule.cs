using DevExpress.Utils;
using DevExpress.Utils.Layout;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Reports;

namespace HospitalAutomation.UI.Modules;

/// <summary>Özet sayılar ve randevu grafikleri.</summary>
public sealed class DashboardModule : ModuleControl
{
    private const int DefaultDays = 30;
    private const int MinContentHeight = 460;

    private readonly KpiCard _patients = new("Kayıtlı hasta", ModuleTheme.Patients);
    private readonly KpiCard _doctors = new("Görevli doktor", ModuleTheme.Doctors);
    private readonly KpiCard _today = new("Bugünkü randevu", ModuleTheme.Appointments);
    private readonly KpiCard _upcoming = new("Bekleyen randevu", ModuleTheme.Departments, "module-waiting");
    private readonly DateEdit _from = Editors.CreateDate(DateTime.Today.AddDays(1 - DefaultDays));
    private readonly DateEdit _to = Editors.CreateDate(DateTime.Today);
    private readonly ChartControl _dailyChart = CreateChart();
    private readonly ChartControl _departmentChart = CreateChart();
    private readonly ChartControl _statusChart = CreateChart();
    private readonly IUserSession _session;
    private DashboardSummary? _summary;
    private int _pendingAccounts;
    private int _loadVersion;

    public DashboardModule(ServiceRunner services, IUserSession session) : base(services)
    {
        _session = session;

        TablePanel layout = BuildLayout();
        var scroller = new XtraScrollableControl { Dock = DockStyle.Fill };
        scroller.Controls.Add(layout);
        Controls.Add(scroller);

        // İçerik pencereyi doldurur; pencere çok küçükse grafikler ezilmesin diye kaydırma çubuğu çıkar
        scroller.SizeChanged += (_, _) =>
            layout.Height = Math.Max(scroller.ClientSize.Height, LogicalToDeviceUnits(MinContentHeight));

        _from.Properties.AllowNullInput = _to.Properties.AllowNullInput = DefaultBoolean.False;
        _from.EditValueChanged += async (_, _) => await RefreshAsync();
        _to.EditValueChanged += async (_, _) => await RefreshAsync();

        AddActions("İstatistik",
            new ModuleAction("Yenile", Icons.Refresh, RefreshAsync) { Shortcut = Keys.F5 },
            new ModuleAction("İstatistik Raporu", Icons.Report, ShowReportAsync)
            {
                Shortcut = Keys.Control | Keys.P,
                CanExecute = () => _summary is not null
            });
    }

    public override string Title => "Genel Bakış";

    public override ModuleTheme Theme => ModuleTheme.Dashboard;

    public override Permission? RequiredPermission => Permission.ViewStatistics;

    public override string StatusText => _summary is null
        ? string.Empty
        : $"Seçili dönemde {_summary.AppointmentsByStatus.Values.Sum()} randevu";

    protected override string Description =>
        $"{GetGreeting()}, {_session.Current?.FullName}. Bugün {DateTime.Today:d MMMM yyyy dddd}." +
        (_pendingAccounts > 0 ? $" {_pendingAccounts} üyelik onayınızı bekliyor." : string.Empty);

    public override async Task RefreshAsync()
    {
        int version = ++_loadVersion;
        DateTime from = _from.DateTime;
        DateTime to = _to.DateTime;
        OperationResult<DashboardSummary> result =
            await Services.RunAsync((IStatisticsService service) => service.GetDashboardAsync(from, to));
        int pendingAccounts = await CountPendingAccountsAsync();

        // Beklerken tarih yeniden değiştiyse bu sonuç eskimiştir
        if (version != _loadVersion || IsDisposed)
        {
            return;
        }

        if (!result.IsSuccess)
        {
            Messages.ShowError(this, result.ErrorMessage);
            return;
        }

        _summary = result.Value;
        _pendingAccounts = pendingAccounts;
        ShowSummary(_summary);
        NotifyStateChanged();
    }

    /// <summary>Yönetici, yeni başvuruları Kullanıcılar ekranını açmadan da fark eder.</summary>
    private async Task<int> CountPendingAccountsAsync()
    {
        if (!_session.Can(Permission.ManageUsers))
        {
            return 0;
        }

        // Sayı okunamazsa grafikler yine de gösterilir; başvurular Kullanıcılar ekranında zaten listelenir
        OperationResult<int> result = await Services.RunAsync((IUserService service) => service.CountPendingAsync());
        return result.IsSuccess ? result.Value : 0;
    }

    private static string GetGreeting() => DateTime.Now.Hour switch
    {
        >= 5 and < 12 => "Günaydın",
        >= 12 and < 18 => "İyi günler",
        _ => "İyi akşamlar"
    };

    private TablePanel BuildLayout()
    {
        var filters = new StackPanel { Dock = DockStyle.Fill, LayoutDirection = StackPanelLayoutDirection.LeftToRight };
        _from.Width = _to.Width = 120;
        filters.Controls.Add(new LabelControl { Text = "Grafik dönemi" });
        filters.Controls.Add(_from);
        filters.Controls.Add(new LabelControl { Text = "-" });
        filters.Controls.Add(_to);

        var layout = new TablePanel { Dock = DockStyle.Top };
        layout.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 86F));
        layout.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Absolute, 42F));
        layout.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 42F));
        layout.Rows.Add(new TablePanelRow(TablePanelEntityStyle.Relative, 58F));

        KpiCard[] cards = [_patients, _doctors, _today, _upcoming];
        for (int column = 0; column < cards.Length; column++)
        {
            layout.Columns.Add(new TablePanelColumn(TablePanelEntityStyle.Relative, 25F));
            AddCell(layout, cards[column], 0, column, 1);
        }

        AddCell(layout, filters, 1, 0, 4);
        AddCell(layout, CreateChartPanel("Günlük randevu sayısı", _dailyChart), 2, 0, 4);
        AddCell(layout, CreateChartPanel("Bölümlere göre randevu", _departmentChart), 3, 0, 2);
        AddCell(layout, CreateChartPanel("Randevu durumları", _statusChart), 3, 2, 2);
        return layout;
    }

    private static void AddCell(TablePanel layout, Control control, int row, int column, int columnSpan)
    {
        layout.Controls.Add(control);
        layout.SetCell(control, row, column);
        layout.SetColumnSpan(control, columnSpan);
    }

    private static GroupControl CreateChartPanel(string title, ChartControl chart)
    {
        var panel = new GroupControl { Text = title, Dock = DockStyle.Fill };
        panel.Controls.Add(chart);
        return panel;
    }

    private static ChartControl CreateChart()
    {
        // Pencere küçülse de eksen yazıları gizlenmesin diye uyarlanan yerleşim kapalıdır
        var chart = new ChartControl { Dock = DockStyle.Fill, AutoLayout = false };
        chart.BorderOptions.Visibility = DefaultBoolean.False;
        chart.EmptyChartText.Text = "Seçilen dönemde randevu yok";
        chart.CrosshairOptions.ShowArgumentLine = false;
        chart.Legend.Border.Visibility = DefaultBoolean.False;
        chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.RightOutside;
        chart.Legend.AlignmentVertical = LegendAlignmentVertical.Center;
        return chart;
    }

    private void ShowSummary(DashboardSummary summary)
    {
        _patients.SetValue(summary.PatientCount);
        _doctors.SetValue(summary.DoctorCount);
        _today.SetValue(summary.TodayAppointmentCount);
        _upcoming.SetValue(summary.UpcomingAppointmentCount);

        _dailyChart.Series.Clear();
        ChartBuilder.AddDailySeries(_dailyChart.Series, summary.AppointmentsByDay);
        ChartBuilder.StyleDailyDiagram(_dailyChart.Diagram, summary.AppointmentsByDay.Values.DefaultIfEmpty().Max());

        _departmentChart.Series.Clear();
        ChartBuilder.AddDepartmentSeries(_departmentChart.Series, summary.AppointmentsByDepartment);
        ChartBuilder.StyleDepartmentDiagram(_departmentChart.Diagram);

        _statusChart.Series.Clear();
        ChartBuilder.AddStatusSeries(_statusChart.Series, summary.AppointmentsByStatus);
    }

    private Task ShowReportAsync()
    {
        if (_summary is not null)
        {
            using var report = new StatisticsReport(_summary, _from.DateTime, _to.DateTime);
            report.ShowPreview(this);
        }

        return Task.CompletedTask;
    }
}
