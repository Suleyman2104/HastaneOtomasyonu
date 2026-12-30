using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;
using HospitalAutomation.UI.Reports;

namespace HospitalAutomation.UI.Modules;

/// <summary>Randevu listesi; muayene, reçete ve randevu durumu işlemleri buradan yapılır.</summary>
public sealed class AppointmentModule : ListModule<Appointment>
{
    private readonly DateEdit _from = Editors.CreateDate();
    private readonly DateEdit _to = Editors.CreateDate();
    private readonly LookUpEdit _doctor = Editors.CreateLookup("Tüm doktorlar");
    private readonly IUserSession _session;
    private bool _isChangingRange;

    public AppointmentModule(ServiceRunner services, IUserSession session) : base(services)
    {
        _session = session;

        Grid.AddColumn("Tarih", appointment => appointment.AppointmentDate.Date, 110, "dd.MM.yyyy ddd");
        Grid.AddColumn("Saat", appointment => appointment.AppointmentDate.ToString("HH:mm"), 50);
        Grid.AddPersonColumn("Hasta", appointment => appointment.Patient?.FullName,
            appointment => appointment.Patient is { } patient ? Avatars.For(patient) : null, 180);

        // Doktor yalnızca kendi randevularını gördüğü için bu iki sütun ona bir bilgi vermez
        if (!IsDoctor)
        {
            Grid.AddColumn("Doktor", appointment => appointment.Doctor?.DisplayName, 200);
            Grid.AddBadgeColumn("Bölüm", appointment => appointment.Doctor?.Department?.Name,
                appointment => Badge.ForDepartment(appointment.Doctor?.Department), 210);
        }

        Grid.AddColumn("Şikâyet", appointment => appointment.Complaint, 260);
        Grid.AddBadgeColumn("Durum", appointment => appointment.Status.GetDisplayName(),
            appointment => Badge.For(appointment.Status), 130);

        BuildFilterPanel();

        AddActions("Randevu",
            new ModuleAction("Yeni", Icons.Add, CreateAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                Shortcut = Keys.Control | Keys.N
            },
            new ModuleAction("Düzenle", Icons.Edit, EditAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                Shortcut = Keys.Control | Keys.E,
                CanExecute = () => HasStatus(AppointmentStatus.Scheduled)
            },
            new ModuleAction("Sil", Icons.Delete, DeleteAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                CanExecute = () => SelectedRow is not null && !HasStatus(AppointmentStatus.Completed)
            });

        AddActions("Durum",
            new ModuleAction("İptal Et", Icons.Cancel, CancelAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                CanExecute = () => HasStatus(AppointmentStatus.Scheduled)
            },
            new ModuleAction("Hasta Gelmedi", Icons.Absent, MarkAsNoShowAsync)
            {
                RequiredPermission = Permission.ManageAppointments,
                CanExecute = () =>
                    HasStatus(AppointmentStatus.Scheduled) && SelectedRow!.AppointmentDate <= DateTime.Now
            });

        AddActions("Muayene",
            new ModuleAction("Muayene", Icons.Examination, OpenExaminationAsync)
            {
                RequiredPermission = Permission.Examine,
                Shortcut = Keys.Control | Keys.M,
                CanExecute = () => CanOpenExamination
            },
            new ModuleAction("Reçete Yazdır", Icons.Prescription, PrintPrescriptionAsync)
            {
                RequiredPermission = Permission.Examine,
                CanExecute = () => HasStatus(AppointmentStatus.Completed)
            },
            new ModuleAction("Hasta Geçmişi", Icons.History, ShowPatientHistoryAsync)
            {
                RequiredPermission = Permission.Examine,
                CanExecute = () => SelectedRow is not null
            },
            new ModuleAction("Muayeneyi Sil", Icons.Delete, DeleteExaminationAsync)
            {
                RequiredPermission = Permission.Examine,
                CanExecute = () => HasStatus(AppointmentStatus.Completed)
            });
    }

    public override string Title => IsDoctor ? "Randevularım" : "Randevular";

    public override ModuleTheme Theme => ModuleTheme.Appointments;

    protected override string Description
    {
        get
        {
            int today = Grid.Rows.Count(appointment =>
                appointment.AppointmentDate.Date == DateTime.Today && appointment.Status != AppointmentStatus.Cancelled);
            int scheduled = Grid.Rows.Count(appointment => appointment.Status == AppointmentStatus.Scheduled);
            string todayText = _from.DateTime <= DateTime.Today && DateTime.Today <= _to.DateTime
                ? $", {today} tanesi bugün"
                : string.Empty;
            return $"Seçili tarihlerde {Grid.Rows.Count} randevu{todayText}, {scheduled} tanesi bekliyor";
        }
    }

    private bool IsDoctor => _session.Current?.Role == UserRole.Doctor;

    private bool CanOpenExamination =>
        HasStatus(AppointmentStatus.Completed) ||
        (HasStatus(AppointmentStatus.Scheduled) && SelectedRow!.AppointmentDate.Date <= DateTime.Today);

    public override async Task RefreshAsync()
    {
        if (!IsDoctor)
        {
            await LoadDoctorsAsync();
        }

        await ReloadAsync();
    }

    protected override Task<OperationResult<IReadOnlyList<Appointment>>> LoadRowsAsync()
    {
        DateTime from = _from.DateTime;
        DateTime to = _to.DateTime;
        int? doctorId = _doctor.GetSelectedId();
        return Services.RunAsync((IAppointmentService service) => service.GetByDateRangeAsync(from, to, doctorId));
    }

    protected override Task OnRowActivatedAsync()
    {
        if (CanOpenExamination && _session.Can(Permission.Examine))
        {
            return OpenExaminationAsync();
        }

        return HasStatus(AppointmentStatus.Scheduled) && _session.Can(Permission.ManageAppointments)
            ? EditAsync()
            : Task.CompletedTask;
    }

    private void BuildFilterPanel()
    {
        _from.Width = _to.Width = 120;
        _doctor.Width = 260;
        _from.Properties.AllowNullInput = _to.Properties.AllowNullInput = DefaultBoolean.False;
        _doctor.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear));
        _doctor.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
            {
                _doctor.EditValue = null;
            }
        };

        FilterPanel.Controls.Add(CreateRangeButton("Bugün", () => (DateTime.Today, DateTime.Today)));
        FilterPanel.Controls.Add(CreateRangeButton("Bu Hafta", GetCurrentWeek));
        FilterPanel.Controls.Add(CreateRangeButton("Bu Ay", GetCurrentMonth));
        FilterPanel.Controls.Add(_from);
        FilterPanel.Controls.Add(new LabelControl { Text = "-" });
        FilterPanel.Controls.Add(_to);
        if (!IsDoctor)
        {
            FilterPanel.Controls.Add(_doctor);
        }

        (_from.DateTime, _to.DateTime) = GetCurrentWeek();
        _from.EditValueChanged += OnFilterChanged;
        _to.EditValueChanged += OnFilterChanged;
        _doctor.EditValueChanged += OnFilterChanged;
    }

    private SimpleButton CreateRangeButton(string caption, Func<(DateTime From, DateTime To)> getRange)
    {
        var button = new SimpleButton { Text = caption, Width = 84 };
        button.Click += async (_, _) =>
        {
            _isChangingRange = true;
            (_from.DateTime, _to.DateTime) = getRange();
            _isChangingRange = false;
            await ReloadAsync();
        };
        return button;
    }

    private static (DateTime From, DateTime To) GetCurrentWeek()
    {
        int daysFromMonday = ((int)DateTime.Today.DayOfWeek + 6) % 7;
        DateTime monday = DateTime.Today.AddDays(-daysFromMonday);
        return (monday, monday.AddDays(6));
    }

    private static (DateTime From, DateTime To) GetCurrentMonth()
    {
        var firstDay = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
        return (firstDay, firstDay.AddMonths(1).AddDays(-1));
    }

    private async void OnFilterChanged(object? sender, EventArgs e)
    {
        if (!_isChangingRange)
        {
            await ReloadAsync();
        }
    }

    private async Task LoadDoctorsAsync()
    {
        OperationResult<IReadOnlyList<Doctor>> doctors =
            await Services.RunAsync((IDoctorService service) => service.GetAllAsync(includeInactive: true));

        // Başarısızsa hatayı randevu listesinin yüklenmesi gösterir
        if (doctors.IsSuccess && !IsDisposed)
        {
            _doctor.SetItems(doctors.Value, doctor => doctor.Department?.Name);
        }
    }

    private bool HasStatus(AppointmentStatus status) => SelectedRow?.Status == status;

    private Task CreateAsync() => OpenAppointmentAsync(new AppointmentDialog(Services, new AppointmentDraft()));

    private Task EditAsync() =>
        SelectedRow is { } appointment
            ? OpenAppointmentAsync(new AppointmentDialog(Services, appointment))
            : Task.CompletedTask;

    /// <summary>Kaydedilen randevu listede seçilir; süzgeçlerin dışında kalıyorsa kullanıcı bilgilendirilir.</summary>
    private async Task OpenAppointmentAsync(AppointmentDialog dialog)
    {
        using (dialog)
        {
            if (dialog.ShowDialog(this) != DialogResult.OK || dialog.SavedAppointment is not { } saved)
            {
                return;
            }

            await ReloadAsync(saved.Id);
            if (SelectedRow?.Id != saved.Id)
            {
                Messages.ShowInfo(this,
                    $"Randevu {saved.AppointmentDate:dd.MM.yyyy HH:mm} için kaydedildi. " +
                    "Listede görmek için tarih aralığını, doktor seçimini veya aramayı değiştiriniz.");
            }
        }
    }

    private async Task OpenExaminationAsync()
    {
        if (await LoadSelectedDetailsAsync() is not { } appointment)
        {
            return;
        }

        using var dialog = new ExaminationDialog(Services, appointment);
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await ReloadAsync();
        }
    }

    private Task ShowPatientHistoryAsync() =>
        SelectedRow?.Patient is { } patient
            ? PatientHistoryReport.ShowAsync(this, Services, patient)
            : Task.CompletedTask;

    private async Task PrintPrescriptionAsync()
    {
        if (await LoadSelectedDetailsAsync() is not { } appointment)
        {
            return;
        }

        if (appointment.MedicalRecord is not { Prescriptions.Count: > 0 })
        {
            Messages.ShowInfo(this, "Bu muayenede ilaç yazılmamış. Muayene ekranından reçeteye ilaç ekleyebilirsiniz.");
            return;
        }

        using var report = new PrescriptionReport(appointment);
        report.ShowPreview(this);
    }

    private Task CancelAsync() => ChangeAsync(
        "Randevu iptal edilsin mi? Bu işlem geri alınamaz.",
        (service, id) => service.CancelAsync(id));

    private Task MarkAsNoShowAsync() => ChangeAsync(
        "Hasta randevuya gelmedi olarak işaretlensin mi? Bu işlem geri alınamaz.",
        (service, id) => service.MarkAsNoShowAsync(id));

    private Task DeleteAsync() => ChangeAsync(
        "Randevu kalıcı olarak silinsin mi?",
        (service, id) => service.DeleteAsync(id));

    private Task DeleteExaminationAsync() => ChangeAsync<IExaminationService>(
        "Muayene kaydı ve reçetesi kalıcı olarak silinsin mi? Randevu yeniden \"Planlandı\" durumuna döner.",
        (service, id) => service.DeleteAsync(id));

    private Task ChangeAsync(string question, Func<IAppointmentService, int, Task<OperationResult>> change) =>
        ChangeAsync<IAppointmentService>(question, change);

    /// <summary>Onay alır, seçili randevuda işlemi yapar ve listeyi yeniler.</summary>
    private async Task ChangeAsync<TService>(string question, Func<TService, int, Task<OperationResult>> change)
        where TService : notnull
    {
        if (SelectedRow is { } appointment &&
            Messages.Confirm(this, $"{appointment.Patient?.FullName}, {appointment.AppointmentDate:dd.MM.yyyy HH:mm}\n\n{question}"))
        {
            await CompleteAsync(await Services.RunAsync((TService service) => change(service, appointment.Id)));
        }
    }

    private async Task<Appointment?> LoadSelectedDetailsAsync()
    {
        if (SelectedRow is not { } selected)
        {
            return null;
        }

        OperationResult<Appointment> result =
            await Services.RunAsync((IAppointmentService service) => service.GetDetailsAsync(selected.Id));

        if (result.IsSuccess)
        {
            return result.Value;
        }

        Messages.ShowError(this, result.ErrorMessage);
        return null;
    }
}
