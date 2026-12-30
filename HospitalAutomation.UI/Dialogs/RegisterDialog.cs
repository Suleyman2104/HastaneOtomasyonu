using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using DevExpress.XtraLayout.Utils;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>
/// Giriş ekranından açılan üyelik penceresi. Personel görevini seçer; doktor adını listeden bulur, danışma görevlisi yazar.
/// </summary>
public sealed class RegisterDialog : AccountDialog
{
    private readonly RolePicker _role = new(RolePermissions.RegistrationRoles);
    private readonly LookUpEdit _doctor = Editors.CreateLookup("Listeden adınızı seçiniz");
    private readonly TextEdit _fullName = Editors.CreateText(EntityLimits.UserFullNameMax);
    private readonly TextEdit _username = Editors.CreateText(EntityLimits.UsernameMax, "ör. ayse.yilmaz");
    private readonly TextEdit _password = Editors.CreatePassword();
    private readonly TextEdit _passwordConfirmation = Editors.CreatePassword();
    private readonly LayoutControlItem _doctorItem;
    private readonly LayoutControlItem _fullNameItem;

    public RegisterDialog(ServiceRunner services)
        : base(services, "Üye ol",
            $"Görevinizi seçiniz. Hesabınız yönetici onayından sonra açılır. Parola: {PasswordPolicy.Description}",
            "Üye Ol", new Size(400, 430), "Vazgeç")
    {
        ShowInTaskbar = false;
        MinimizeBox = false;

        LayoutControlItem role = AddControl(string.Empty, _role);
        role.SizeConstraintsType = SizeConstraintsType.Custom;
        role.MinSize = new Size(200, 64);
        role.MaxSize = new Size(0, 64);
        _doctorItem = AddField("Ad soyad", _doctor, nameof(UserInput.DoctorId));
        _fullNameItem = AddField("Ad soyad", _fullName, nameof(UserInput.FullName));
        AddField("Kullanıcı adı", _username, nameof(UserInput.Username));
        LayoutControlItem password = AddField("Parola", _password, nameof(UserInput.Password));
        AddField("Parola (tekrar)", _passwordConfirmation, nameof(UserInput.PasswordConfirmation), password);

        _role.SelectedRoleChanged += (_, _) => ShowNameField();
        ShowNameField();
    }

    /// <summary>Başvuru yapılan hesabın kullanıcı adı; giriş penceresine aktarılır.</summary>
    public string Username => _username.Text;

    private bool IsDoctor => _role.SelectedRole == UserRole.Doctor;

    protected override async Task LoadDataAsync()
    {
        IReadOnlyList<RegistrationDoctor> doctors = await LoadOrCloseAsync(
            Services.RunAsync((IUserService service) => service.GetDoctorsForRegistrationAsync())) ?? [];
        _doctor.Properties.DataSource = doctors
            .Select(doctor => new LookupItem(doctor.Id, doctor.Name, doctor.DepartmentName))
            .ToList();
    }

    protected override Task<OperationResult> SaveAsync()
    {
        var input = new UserInput
        {
            Role = _role.SelectedRole,
            DoctorId = IsDoctor ? _doctor.GetSelectedId() : null,
            FullName = _fullName.Text,
            Username = _username.Text,
            Password = _password.Text,
            PasswordConfirmation = _passwordConfirmation.Text
        };
        return Services.RunAsync((IUserService service) => service.RegisterAsync(input));
    }

    private void ShowNameField()
    {
        _doctorItem.Visibility = IsDoctor ? LayoutVisibility.Always : LayoutVisibility.Never;
        _fullNameItem.Visibility = IsDoctor ? LayoutVisibility.Never : LayoutVisibility.Always;
    }
}
