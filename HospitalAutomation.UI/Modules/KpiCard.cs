using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Modules;

/// <summary>Genel Bakış ekranının üstündeki renkli özet kutusu: simge, açıklama ve tek bir sayı.</summary>
public sealed class KpiCard : PaintedControl
{
    private readonly ModuleTheme _theme;
    private readonly string _icon;

    /// <param name="caption">Sayının ne anlattığı.</param>
    /// <param name="theme">Kutunun rengi.</param>
    /// <param name="icon">Verilmezse temanın simgesi kullanılır.</param>
    public KpiCard(string caption, ModuleTheme theme, string? icon = null)
    {
        _theme = theme;
        _icon = icon ?? theme.IconName;
        Text = caption;
        Dock = DockStyle.Fill;
        SetValue(null);
    }

    public string ValueText { get; private set; } = string.Empty;

    public void SetValue(int? value)
    {
        ValueText = value?.ToString("N0") ?? "-";
        AccessibleName = $"{Text}: {ValueText}";
        Invalidate();
    }

    protected override void PaintContent(Graphics graphics)
    {
        FillRounded(graphics, new Rectangle(0, 0, Width, Height), Scaled(12), _theme.Tint);

        int iconSize = Scaled(44);
        var icon = new Rectangle(Scaled(16), (Height - iconSize) / 2, iconSize, iconSize);
        graphics.DrawImageUnscaled(Drawings.Render(_icon, icon.Size), icon.Location);

        using Font captionFont = CreateFont(10F);
        using Font valueFont = CreateFont(20F, FontStyle.Bold);
        int left = icon.Right + Scaled(14);
        int width = Width - left - Scaled(8);
        int top = (Height - captionFont.Height - valueFont.Height) / 2;

        DrawText(graphics, Text, captionFont, _theme.Accent, new Rectangle(left, top, width, captionFont.Height));
        DrawText(graphics, ValueText, valueFont, _theme.Accent,
            new Rectangle(left, top + captionFont.Height, width, valueFont.Height));
    }
}
