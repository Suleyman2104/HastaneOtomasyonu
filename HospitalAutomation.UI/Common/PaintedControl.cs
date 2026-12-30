using System.Drawing.Drawing2D;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// Kendi görünümünü çizen kutuların temel sınıfı. Titremeyi önler, temanın zemin rengini kullanır ve
/// ölçüleri ekran ölçeğine çevirir.
/// </summary>
public abstract class PaintedControl : Control
{
    protected PaintedControl()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.UserPaint | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }

    protected sealed override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(LookAndFeelHelper.GetSystemColor(UserLookAndFeel.Default, SystemColors.Control));
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        PaintContent(e.Graphics);
    }

    protected abstract void PaintContent(Graphics graphics);

    protected int Scaled(int logicalPixels) => LogicalToDeviceUnits(logicalPixels);

    protected static Font CreateFont(float size, FontStyle style = FontStyle.Regular) =>
        new(WindowsFormsSettings.DefaultFont.FontFamily, size, style);

    protected static void FillRounded(Graphics graphics, Rectangle bounds, int radius, Color color)
    {
        using var brush = new SolidBrush(color);
        using GraphicsPath path = CreateRoundedPath(bounds, radius);
        graphics.FillPath(brush, path);
    }

    /// <summary>Tek satır yazar; sığmayan metnin sonuna üç nokta koyar.</summary>
    protected static void DrawText(Graphics graphics, string text, Font font, Color color, Rectangle bounds) =>
        TextRenderer.DrawText(
            graphics, text, font, bounds, color,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

    internal static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        if (radius <= 0)
        {
            path.AddRectangle(bounds);
            return path;
        }

        int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
