using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Kullanıcı girişi. Başarılı girişte oturum açılır ve pencere kapanır. Hesabı olmayan personel buradan üye olur.</summary>
public sealed class LoginDialog : AccountDialog
{
    private readonly TextEdit _username = Editors.CreateText(EntityLimits.UsernameMax);
    private readonly TextEdit _password = Editors.CreatePassword();
    private readonly SimpleButton _register = new()
    {
        Text = "Hesabınız yok mu? Üye olun",
        PaintStyle = PaintStyles.Light
    };

    public LoginDialog(ServiceRunner services)
        : base(services, "Hoş geldiniz", "Devam etmek için hesabınızla giriş yapınız.", "Giriş Yap", new Size(380, 420))
    {
        AddField("Kullanıcı adı", _username);
        AddField("Parola", _password);
        AddControl(string.Empty, _register);

        _register.Appearance.ForeColor = DXSkinColors.ForeColors.Hyperlink;
        _register.Click += (_, _) => OpenRegistration();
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

    private void OpenRegistration()
    {
        using var dialog = new RegisterDialog(Services);
        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _username.Text = dialog.Username;
        _password.Text = string.Empty;
        _password.Focus();
        Messages.ShowInfo(this, "Üyelik başvurunuz alındı. Yönetici onayladıktan sonra bu hesapla giriş yapabilirsiniz.");
    }
}
