using DevExpress.XtraEditors;

namespace HospitalAutomation.UI.Common;

/// <summary>Kullanıcıya gösterilen bilgi, hata ve onay pencereleri.</summary>
public static class Messages
{
    public const string ApplicationName = "Hastane Otomasyonu";

    public static void ShowInfo(IWin32Window? owner, string text) =>
        XtraMessageBox.Show(owner, text, ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Information);

    public static void ShowError(IWin32Window? owner, string text) =>
        XtraMessageBox.Show(owner, text, ApplicationName, MessageBoxButtons.OK, MessageBoxIcon.Warning);

    /// <summary>Evet/Hayır sorar. Yanlışlıkla onaylanmasın diye varsayılan düğme "Hayır"dır.</summary>
    public static bool Confirm(IWin32Window? owner, string text) =>
        XtraMessageBox.Show(
            owner, text, ApplicationName, MessageBoxButtons.YesNo, MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2) == DialogResult.Yes;
}
