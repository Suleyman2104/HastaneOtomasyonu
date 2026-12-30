using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

public sealed class DoctorDialog : PersonDialog<IDoctorService, Doctor, DoctorInput>
{
    private readonly ImageComboBoxEdit _title;
    private readonly LookUpEdit _department = Editors.CreateLookup("Bölüm seçiniz");
    private readonly TextEdit _roomNumber = Editors.CreateText(EntityLimits.RoomNumberMax, "isteğe bağlı");

    public DoctorDialog(ServiceRunner services, Doctor? doctor)
        : base(services, ModuleTheme.Doctors, "Doktor", doctor, new Size(620, 290))
    {
        _title = Editors.CreateEnum(doctor?.Title ?? DoctorTitle.Specialist);
        _department.EditValue = doctor?.DepartmentId;
        _roomNumber.Text = doctor?.RoomNumber;

        AddEditor("Bölüm", _department, nameof(DoctorInput.DepartmentId));
        LayoutControlItem title = AddEditor("Unvan", _title, nameof(DoctorInput.Title));
        AddEditor("Oda no", _roomNumber, nameof(DoctorInput.RoomNumber), title);
    }

    protected override async Task LoadDataAsync()
    {
        IReadOnlyList<Department>? departments = await LoadOrCloseAsync(
            Services.RunAsync((IDepartmentService service) => service.GetAllAsync()));

        if (departments is not null)
        {
            _department.SetItems(departments);
        }
    }

    protected override DoctorInput ReadDetails() => new()
    {
        Title = (DoctorTitle)_title.EditValue,
        DepartmentId = _department.GetSelectedId() ?? 0,
        RoomNumber = _roomNumber.Text
    };
}
