using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>
/// Uygulama ilk kez açıldığında yönetici hesabını oluşturur. Böylece kodda veya veritabanında
/// herkesin bildiği hazır bir parola bulunmaz.
/// </summary>
public sealed class FirstAdministratorDialog : AccountDialog
{
    private readonly TextEdit _fullName = Editors.CreateText(EntityLimits.UserFullNameMax);
    private readonly TextEdit _username = Editors.CreateText(EntityLimits.UsernameMax, "ör. yonetici");
    private readonly TextEdit _password = Editors.CreatePassword();
    private readonly TextEdit _passwordConfirmation = Editors.CreatePassword();

    public FirstAdministratorDialog(ServiceRunner services)
        : base(services, "İlk kurulum",
            $"Yönetici hesabını oluşturunuz. Diğer kullanıcıları daha sonra bu hesapla eklersiniz. Parola: {PasswordPolicy.Description}",
            "Hesabı Oluştur", new Size(400, 500))
    {
        AddField("Ad soyad", _fullName, nameof(UserInput.FullName));
        AddField("Kullanıcı adı", _username, nameof(UserInput.Username));
        AddField("Parola", _password, nameof(UserInput.Password));
        AddField("Parola (tekrar)", _passwordConfirmation, nameof(UserInput.PasswordConfirmation));
    }

    protected override async Task<OperationResult> SaveAsync()
    {
        var input = new UserInput
        {
            FullName = _fullName.Text,
            Username = _username.Text,
            Password = _password.Text,
            PasswordConfirmation = _passwordConfirmation.Text
        };
        return await Services.RunAsync(
            (IAuthenticationService service) => service.CreateFirstAdministratorAsync(input));
    }
}
