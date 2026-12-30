namespace HospitalAutomation.UI.Common;

/// <summary>Ekranların ve pencerelerin üstündeki renkli başlık: solda ad ve kısa bilgi, sağda ekranın çizimi.</summary>
public sealed class ModuleBanner : PaintedControl
{
    private static readonly Size IllustrationSize = new(260, 80);

    private readonly ModuleTheme _theme;
    private readonly int _cornerRadius;
    private readonly int _bottomGap;
    private string _description = string.Empty;

    private ModuleBanner(ModuleTheme theme, string title, int height, int cornerRadius, int bottomGap)
    {
        _theme = theme;
        _cornerRadius = cornerRadius;
        _bottomGap = bottomGap;
        Text = AccessibleName = title;
        Height = height + bottomGap;
        Dock = DockStyle.Top;
    }

    /// <summary>Başlığın altındaki bilgi satırı, ör. "12 doktor, 8 bölümde görev yapıyor".</summary>
    public string Description
    {
        get => _description;
        set
        {
            if (_description != value)
            {
                _description = value;
                Invalidate();
            }
        }
    }

    public static ModuleBanner ForScreen(ModuleTheme theme, string title) => new(theme, title, 74, 12, 8);

    public static ModuleBanner ForDialog(ModuleTheme theme, string title) => new(theme, title, 60, 0, 0);

    protected override void PaintContent(Graphics graphics)
    {
        var bounds = new Rectangle(0, 0, Width, Height - Scaled(_bottomGap));
        FillRounded(graphics, bounds, Scaled(_cornerRadius), _theme.Accent);

        int margin = Scaled(20);
        int illustrationWidth = bounds.Height * IllustrationSize.Width / IllustrationSize.Height;
        var illustration = new Rectangle(
            bounds.Right - Scaled(14) - illustrationWidth, bounds.Top, illustrationWidth, bounds.Height);
        int textWidth = illustration.Left - margin;

        // Dar pencerede yazı çizimden önemlidir
        if (textWidth >= Scaled(200))
        {
            graphics.DrawImageUnscaled(Drawings.Render(_theme.Name, illustration.Size), illustration.Location);
        }
        else
        {
            textWidth = bounds.Width - 2 * margin;
        }

        bool hasDescription = Description.Length > 0;
        using Font titleFont = CreateFont(hasDescription ? 16F : 14F, FontStyle.Bold);
        int titleHeight = titleFont.Height;
        using Font descriptionFont = CreateFont(10F);
        int descriptionHeight = hasDescription ? descriptionFont.Height + Scaled(2) : 0;
        int top = bounds.Top + (bounds.Height - titleHeight - descriptionHeight) / 2;

        DrawText(graphics, Text, titleFont, Color.White, new Rectangle(margin, top, textWidth, titleHeight));
        if (hasDescription)
        {
            DrawText(graphics, Description, descriptionFont, _theme.Tint,
                new Rectangle(margin, top + titleHeight + Scaled(2), textWidth, descriptionFont.Height));
        }
    }
}
