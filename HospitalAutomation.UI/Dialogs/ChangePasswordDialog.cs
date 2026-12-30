using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Oturumu açık kullanıcının kendi parolasını değiştirdiği pencere.</summary>
public sealed class ChangePasswordDialog : EditDialog
{
    private readonly TextEdit _current = Editors.CreatePassword();
    private readonly TextEdit _new = Editors.CreatePassword();
    private readonly TextEdit _confirmation = Editors.CreatePassword();

    public ChangePasswordDialog(ServiceRunner services)
        : base(services, ModuleTheme.Users, "Parola Değiştir", new Size(520, 210))
    {
        AddEditor("Mevcut parola", _current, nameof(PasswordChangeInput.CurrentPassword));
        AddEditor("Yeni parola", _new, nameof(PasswordChangeInput.NewPassword));
        AddEditor("Yeni parola (tekrar)", _confirmation, nameof(PasswordChangeInput.NewPasswordConfirmation));
        AddControl(string.Empty, new LabelControl { Text = $"Yeni parola: {PasswordPolicy.Description}" });
    }

    protected override Task<OperationResult> SaveAsync()
    {
        var input = new PasswordChangeInput
        {
            CurrentPassword = _current.Text,
            NewPassword = _new.Text,
            NewPasswordConfirmation = _confirmation.Text
        };
        return Services.RunAsync((IAuthenticationService service) => service.ChangePasswordAsync(input));
    }
}
