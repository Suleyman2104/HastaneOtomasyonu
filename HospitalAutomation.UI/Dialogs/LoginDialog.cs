using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Kullanıcı girişi. Başarılı girişte oturum açılır ve pencere kapanır.</summary>
public sealed class LoginDialog : AccountDialog
{
    private readonly TextEdit _username = Editors.CreateText(EntityLimits.UsernameMax);
    private readonly TextEdit _password = Editors.CreatePassword();

    public LoginDialog(ServiceRunner services)
        : base(services, "Hoş geldiniz", "Devam etmek için hesabınızla giriş yapınız.", "Giriş Yap", new Size(380, 400))
    {
        AddField("Kullanıcı adı", _username);
        AddField("Parola", _password);
    }

    protected override async Task<OperationResult> SaveAsync()
    {
        string username = _username.Text;
        string password = _password.Text;
        OperationResult result =
            await Services.RunAsync((IAuthenticationService service) => service.SignInAsync(username, password));

        if (!result.IsSuccess)
        {
            _password.Text = string.Empty;
            _password.Focus();
        }

        return result;
    }
}
