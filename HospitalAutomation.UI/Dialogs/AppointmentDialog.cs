using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraLayout;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Yeni randevu penceresinin önceden dolu gelecek alanları (ör. yapay zekânın önerdiği bölüm).</summary>
public sealed record AppointmentDraft
{
    public int? PatientId { get; init; }

    public int? DepartmentId { get; init; }

    public string? Complaint { get; init; }
}

/// <summary>Randevu verme ve düzenleme. Yalnızca doktorun boş olduğu saatler listelenir.</summary>
public sealed class AppointmentDialog : EditDialog
{
    private readonly Appointment? _appointment;
    private readonly LookUpEdit _patient = Editors.CreateLookup("Hasta seçiniz");
    private readonly LookUpEdit _department = Editors.CreateLookup("Tüm bölümler");
    private readonly LookUpEdit _doctor = Editors.CreateLookup("Doktor seçiniz");
    private readonly DateEdit _date;
    private readonly ImageComboBoxEdit _time = new();
    private readonly MemoEdit _complaint = Editors.CreateMemo(EntityLimits.ComplaintMax);
    private IReadOnlyList<Doctor> _doctors = [];
    private int _slotVersion;

    public AppointmentDialog(ServiceRunner services, AppointmentDraft draft) : this(services, null, draft)
    {
    }

    public AppointmentDialog(ServiceRunner services, Appointment appointment)
        : this(services, appointment, new AppointmentDraft
        {
            PatientId = appointment.PatientId,
            Complaint = appointment.Complaint
        })
    {
    }

    private AppointmentDialog(ServiceRunner services, Appointment? appointment, AppointmentDraft draft)
        : base(services, ModuleTheme.Appointments,
            appointment is null ? "Yeni Randevu" : "Randevuyu Düzenle", new Size(620, 400))
    {
        _appointment = appointment;

        _patient.EditValue = draft.PatientId;
        _patient.Enabled = appointment is null;
        _department.EditValue = draft.DepartmentId;
        _complaint.Text = draft.Complaint;

        _date = Editors.CreateDate(appointment?.AppointmentDate.Date ?? GetFirstWorkingDay());
        _date.Properties.MinValue = _date.DateTime < DateTime.Today ? _date.DateTime : DateTime.Today;
        _date.Properties.AllowNullInput = DefaultBoolean.False;
        _date.Properties.DisableCalendarDate += (_, e) => e.IsDisabled = !AppointmentSchedule.IsWorkingDay(e.Date);

        // Bölüm seçimi "x" düğmesiyle temizlenince yeniden tüm doktorlar listelenir
        _department.Properties.Buttons.Add(new EditorButton(ButtonPredefines.Clear));
        _department.ButtonClick += (_, e) =>
        {
            if (e.Button.Kind == ButtonPredefines.Clear)
            {
                _department.EditValue = null;
            }
        };

        AddEditor("Hasta", _patient, nameof(AppointmentInput.PatientId));
        AddEditor("Bölüm", _department);
        AddEditor("Doktor", _doctor, nameof(AppointmentInput.DoctorId));
        LayoutControlItem date = AddEditor("Tarih", _date);
        AddEditor("Saat", _time, nameof(AppointmentInput.AppointmentDate), date);
        AddEditor("Şikâyet", _complaint, nameof(AppointmentInput.Complaint));
    }

    /// <summary>Kaydedilen randevu; pencere kapanınca listede bu kayıt seçilir.</summary>
    public Appointment? SavedAppointment { get; private set; }

    protected override async Task LoadDataAsync()
    {
        Task<OperationResult<IReadOnlyList<Patient>>> patients =
            Services.RunAsync((IPatientService service) => service.GetAllAsync());
        Task<OperationResult<IReadOnlyList<Department>>> departments =
            Services.RunAsync((IDepartmentService service) => service.GetAllAsync());
        Task<OperationResult<IReadOnlyList<Doctor>>> doctors =
            Services.RunAsync((IDoctorService service) => service.GetAllAsync());

        if (await LoadOrCloseAsync(patients) is not { } patientList ||
            await LoadOrCloseAsync(departments) is not { } departmentList ||
            await LoadOrCloseAsync(doctors) is not { } doctorList)
        {
            return;
        }

        _doctors = doctorList;
        _patient.SetItems(patientList, patient => $"{patient.IdentityNumber}  •  {patient.Phone}");
        _department.SetItems(departmentList);
        ListDoctors();
        _doctor.EditValue = _appointment?.DoctorId;
        await ListSlotsAsync();

        _department.EditValueChanged += (_, _) => ListDoctors();
        _doctor.EditValueChanged += async (_, _) => await ListSlotsAsync();
        _date.EditValueChanged += async (_, _) => await ListSlotsAsync();
    }

    protected override async Task<OperationResult> SaveAsync()
    {
        var input = new AppointmentInput
        {
            PatientId = _patient.GetSelectedId() ?? 0,
            DoctorId = _doctor.GetSelectedId() ?? 0,
            AppointmentDate = _time.EditValue as DateTime? ?? default,
            Complaint = _complaint.Text
        };

        OperationResult<Appointment> result = await Services.RunAsync((IAppointmentService service) => _appointment is null
            ? service.CreateAsync(input)
            : service.UpdateAsync(_appointment.Id, input));

        if (result.IsSuccess)
        {
            SavedAppointment = result.Value;
        }

        return result;
    }

    /// <summary>Randevu verilebilecek ilk günü bulur; mesai bittiyse sonraki iş gününe geçer.</summary>
    private static DateTime GetFirstWorkingDay()
    {
        DateTime day = DateTime.Today;
        if (DateTime.Now.TimeOfDay > AppointmentSchedule.ClosingTime - AppointmentSchedule.SlotDuration)
        {
            day = day.AddDays(1);
        }

        while (!AppointmentSchedule.IsWorkingDay(day))
        {
            day = day.AddDays(1);
        }

        return day;
    }

    private void ListDoctors()
    {
        int? departmentId = _department.GetSelectedId();
        List<Doctor> doctors =
            _doctors.Where(doctor => departmentId is null || doctor.DepartmentId == departmentId).ToList();

        _doctor.SetItems(doctors, doctor => doctor.Department?.Name);
        if (doctors.TrueForAll(doctor => doctor.Id != _doctor.GetSelectedId()))
        {
            _doctor.EditValue = null;
        }
    }

    private async Task ListSlotsAsync()
    {
        int version = ++_slotVersion;
        DateTime day = _date.DateTime.Date;
        _time.Properties.Items.Clear();

        if (_doctor.GetSelectedId() is not { } doctorId)
        {
            ShowSlots([], "Önce doktor seçiniz");
            return;
        }

        OperationResult<IReadOnlyList<DateTime>> result = await Services.RunAsync(
            (IAppointmentService service) => service.GetAvailableSlotsAsync(doctorId, day));

        // Beklerken doktor veya tarih yeniden değiştiyse bu sonuç eskimiştir
        if (version != _slotVersion || IsDisposed)
        {
            return;
        }

        if (!result.IsSuccess)
        {
            ShowSlots([], "Saatler alınamadı");
            Messages.ShowError(this, result.ErrorMessage);
            return;
        }

        // Düzenlenen randevunun kendi saati dolu görünür, yine de seçilebilmelidir
        IEnumerable<DateTime> slots = result.Value;
        if (_appointment is not null && _appointment.DoctorId == doctorId && _appointment.AppointmentDate.Date == day)
        {
            slots = slots.Append(_appointment.AppointmentDate).Distinct().Order();
        }

        ShowSlots(slots.ToList(), "Bu gün için boş saat yok");
    }

    private void ShowSlots(IReadOnlyList<DateTime> slots, string emptyText)
    {
        DateTime? selected = _time.EditValue as DateTime? ?? _appointment?.AppointmentDate;

        foreach (DateTime slot in slots)
        {
            _time.Properties.Items.Add(new ImageComboBoxItem(slot.ToString("HH:mm"), slot));
        }

        // Tarih değişse de aynı saat boşsa seçim korunur
        _time.EditValue = slots
            .Where(slot => slot.TimeOfDay == selected?.TimeOfDay)
            .Cast<DateTime?>()
            .FirstOrDefault();
        _time.Properties.NullText = slots.Count > 0 ? "Saat seçiniz" : emptyText;
        _time.Enabled = slots.Count > 0;
    }
}
