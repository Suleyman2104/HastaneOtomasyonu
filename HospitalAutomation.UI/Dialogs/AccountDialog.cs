using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

/// <summary>Ana pencereden önce açılan giriş, üyelik ve ilk kurulum pencerelerinin ortak görünümü: solda çizim, sağda form.</summary>
public abstract class AccountDialog : EditDialog
{
    private const int SidePanelWidth = 320;

    protected AccountDialog(
        ServiceRunner services, string heading, string explanation, string saveCaption, Size formSize,
        string cancelCaption = "Çıkış")
        : base(services, null, Messages.ApplicationName, new Size(formSize.Width + SidePanelWidth, formSize.Height),
            saveCaption, cancelCaption)
    {
        IconOptions.ShowIcon = true;
        IconOptions.SvgImage = Icons.Hospital;
        ShowInTaskbar = true;
        MinimizeBox = true;
        StartPosition = FormStartPosition.CenterScreen;

        Controls.Add(new SidePanel { Width = SidePanelWidth, Dock = DockStyle.Left });

        FormLayout.Root.Padding = new DevExpress.XtraLayout.Utils.Padding(24, 24, 28, 0);
        AddControl(string.Empty, CreateLabel(heading, fontSizeDelta: 9, FontStyle.Bold));
        AddControl(string.Empty, CreateLabel(explanation, fontSizeDelta: 1, FontStyle.Regular));
    }

    // Bu pencerelerde kaybolacak bir çalışma yoktur; sorulmadan kapanırlar
    protected override bool ConfirmsUnsavedChanges => false;

    /// <summary>Giriş alanını, adı üstünde olacak şekilde ekler.</summary>
    protected LayoutControlItem AddField(
        string caption, BaseEdit editor, string? propertyName = null, BaseLayoutItem? relativeTo = null)
    {
        LayoutControlItem item = AddEditor(caption, editor, propertyName, relativeTo);
        item.TextLocation = Locations.Top;
        return item;
    }

    private static LabelControl CreateLabel(string text, int fontSizeDelta, FontStyle style)
    {
        var label = new LabelControl { Text = text, AutoSizeMode = LabelAutoSizeMode.Vertical };
        label.Appearance.FontSizeDelta = fontSizeDelta;
        label.Appearance.FontStyleDelta = style;
        label.Appearance.TextOptions.WordWrap = WordWrap.Wrap;
        return label;
    }

    private sealed class SidePanel : PaintedControl
    {
        private static readonly Size Illustration = new(300, 250);

        protected override void PaintContent(Graphics graphics)
        {
            ModuleTheme theme = ModuleTheme.Dashboard;
            graphics.Clear(theme.Accent);

            int margin = Scaled(24);
            using Font titleFont = CreateFont(17F, FontStyle.Bold);
            using Font subtitleFont = CreateFont(10F);
            DrawText(graphics, Messages.ApplicationName, titleFont, Color.White,
                new Rectangle(margin, margin, Width - 2 * margin, titleFont.Height));
            DrawText(graphics, "Randevu, muayene ve hasta takibi", subtitleFont, theme.Tint,
                new Rectangle(margin, margin + titleFont.Height + Scaled(4), Width - 2 * margin, subtitleFont.Height));

            var size = new Size(Width, Width * Illustration.Height / Illustration.Width);
            graphics.DrawImageUnscaled(Drawings.Render("login", size), 0, Height - size.Height);
        }
    }
}
