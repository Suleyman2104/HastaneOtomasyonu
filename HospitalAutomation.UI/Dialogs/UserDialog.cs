using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Kullanıcı hesabı ekleme ve düzenleme. Düzenlemede parola alanları boş bırakılırsa parola değişmez.</summary>
public sealed class UserDialog : CrudDialog<IUserService, User, UserInput>
{
    private readonly ImageComboBoxEdit _role;
    private readonly LookUpEdit _doctor = Editors.CreateLookup("Doktor seçiniz");
    private readonly TextEdit _fullName = Editors.CreateText(EntityLimits.UserFullNameMax);
    private readonly TextEdit _username = Editors.CreateText(EntityLimits.UsernameMax, "ör. ayse.yilmaz");
    private readonly TextEdit _password = Editors.CreatePassword();
    private readonly TextEdit _passwordConfirmation = Editors.CreatePassword();
    private IReadOnlyList<Doctor> _doctors = [];

    public UserDialog(ServiceRunner services, User? user)
        : base(services, ModuleTheme.Users, "Kullanıcı", user, new Size(620, 230))
    {
        _role = Editors.CreateEnum(user?.Role ?? UserRole.Receptionist);
        _doctor.EditValue = user?.DoctorId;
        _fullName.Text = user?.FullName;
        _username.Text = user?.Username;

        LayoutControlItem role = AddEditor("Rol", _role, nameof(UserInput.Role));
        AddEditor("Doktor", _doctor, nameof(UserInput.DoctorId), role);
        LayoutControlItem fullName = AddEditor("Ad soyad", _fullName, nameof(UserInput.FullName));
        AddEditor("Kullanıcı adı", _username, nameof(UserInput.Username), fullName);
        LayoutControlItem password = AddEditor("Parola", _password, nameof(UserInput.Password));
        AddEditor("Parola (tekrar)", _passwordConfirmation, nameof(UserInput.PasswordConfirmation), password);
        AddControl(string.Empty, new LabelControl
        {
            Text = user is null
                ? $"Parola: {PasswordPolicy.Description}"
                : $"Parolayı değiştirmek istemiyorsanız boş bırakınız. Yeni parola: {PasswordPolicy.Description}"
        });

        _role.EditValueChanged += (_, _) => UpdateDoctorField();
        _doctor.EditValueChanged += (_, _) => FillNameFromDoctor();
        UpdateDoctorField();
    }

    private bool IsDoctorAccount => (UserRole)_role.EditValue == UserRole.Doctor;

    protected override async Task LoadDataAsync()
    {
        _doctors = await LoadOrCloseAsync(
            Services.RunAsync((IDoctorService service) => service.GetAllAsync())) ?? [];
        _doctor.SetItems(_doctors, doctor => doctor.Department?.Name);
    }

    protected override UserInput ReadInput() => new()
    {
        Username = _username.Text,
        FullName = _fullName.Text,
        Role = (UserRole)_role.EditValue,
        DoctorId = IsDoctorAccount ? _doctor.GetSelectedId() : null,
        Password = _password.Text,
        PasswordConfirmation = _passwordConfirmation.Text
    };

    private void UpdateDoctorField()
    {
        _doctor.Enabled = IsDoctorAccount;
        if (!IsDoctorAccount)
        {
            _doctor.EditValue = null;
        }
    }

    private void FillNameFromDoctor()
    {
        if (_doctors.FirstOrDefault(doctor => doctor.Id == _doctor.GetSelectedId()) is { } doctor)
        {
            _fullName.Text = doctor.FullName;
        }
    }
}
