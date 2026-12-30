using System.Drawing.Drawing2D;
using DevExpress.Utils;
using DevExpress.Utils.Drawing;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.UI.Common;

/// <summary>Listelerdeki renkli etiket. Renk yalnızca destektir; anlam her zaman yazıyla da verilir.</summary>
/// <param name="Color">Etiketin ana rengi; zemin bu rengin açık, yazı koyu tonudur.</param>
/// <param name="Icon">Çizim adı. Verilmezse simge yerine renkli bir nokta konur.</param>
public sealed record Badge(Color Color, string? Icon = null)
{
    private const float TintAmount = 0.86F;
    private const float ShadeAmount = 0.5F;

    // Bölümler veritabanından geldiği için ada göre eşleştirilir; tanınmayan bölüm genel simgeyi alır.
    private static readonly (string Keyword, string Icon, string Color)[] DepartmentStyles =
    [
        ("kardiyo", "cardiology", "#E24B4A"),
        ("kalp", "cardiology", "#E24B4A"),
        ("nöro", "neurology", "#7F77DD"),
        ("beyin", "neurology", "#7F77DD"),
        ("göz", "eye", "#BA7517"),
        ("dahiliye", "internal", "#378ADD"),
        ("iç hastalık", "internal", "#378ADD"),
        ("ortopedi", "orthopedics", "#639922"),
        ("kulak", "ear", "#0F6E56"),
        ("dermatoloji", "dermatology", "#D4537E"),
        ("cilt", "dermatology", "#D4537E"),
        ("çocuk", "pediatrics", "#D85A30")
    ];

    public static Badge For(AppointmentStatus status) => new(StatusColors.Get(status));

    public static Badge For(UserRole role) => new(role switch
    {
        UserRole.Administrator => ColorTranslator.FromHtml("#BA7517"),
        UserRole.Receptionist => ColorTranslator.FromHtml("#7F77DD"),
        UserRole.Doctor => ColorTranslator.FromHtml("#1D9E75"),
        _ => Color.Gray
    });

    /// <summary>Yalnızca pasif kayıtlar işaretlenir; kayıtların çoğu aktif olduğu için onlar düz yazı kalır.</summary>
    public static Badge? For(BaseEntity entity) => entity.IsActive ? null : new Badge(Color.Gray);

    /// <summary>Hesaplarda pasif kayıtların yanında onay bekleyen üyelikler de işaretlenir.</summary>
    public static Badge? For(User user) => user is { IsActive: true, IsApproved: false }
        ? new Badge(ColorTranslator.FromHtml("#D85A30"))
        : For((BaseEntity)user);

    public static Badge? ForDepartment(Department? department)
    {
        if (department is null)
        {
            return null;
        }

        foreach ((string keyword, string icon, string color) in DepartmentStyles)
        {
            if (department.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase))
            {
                return new Badge(ColorTranslator.FromHtml(color), $"department-{icon}");
            }
        }

        return new Badge(ColorTranslator.FromHtml("#5F5E5A"), "department-general");
    }

    /// <summary>Etiketi hücrenin içine, metnin uzunluğu kadar genişlikte çizer.</summary>
    public void Draw(GraphicsCache cache, Rectangle cell, string text, AppearanceObject appearance)
    {
        if (text.Length == 0)
        {
            return;
        }

        int unit = cell.Height;
        int padding = unit / 4;
        int iconSize = Icon is null ? unit / 4 : unit / 2;
        int textWidth = (int)Math.Ceiling(appearance.CalcTextSize(cache, text, 0).Width);
        var pill = new Rectangle(
            cell.X + 2, cell.Y + unit / 10,
            Math.Min(cell.Width - 4, textWidth + iconSize + padding * 3), unit - 2 * (unit / 10));
        if (pill.Width < iconSize + padding * 2)
        {
            return;
        }

        SmoothingMode previousMode = cache.Graphics.SmoothingMode;
        cache.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using (GraphicsPath path = PaintedControl.CreateRoundedPath(pill, pill.Height / 2))
        {
            cache.FillPath(cache.GetSolidBrush(Blend(Color, Color.White, TintAmount)), path);
        }

        var icon = new Rectangle(pill.X + padding, pill.Y + (pill.Height - iconSize) / 2, iconSize, iconSize);
        if (Icon is null)
        {
            cache.FillEllipse(cache.GetSolidBrush(Color), icon);
        }
        else
        {
            cache.DrawImage(Drawings.Render(Icon, icon.Size), icon.Location);
        }

        cache.Graphics.SmoothingMode = previousMode;

        var textBounds = Rectangle.FromLTRB(icon.Right + padding / 2 + 1, pill.Top, pill.Right - padding / 2, pill.Bottom);
        using var textAppearance = (AppearanceObject)appearance.Clone();
        textAppearance.ForeColor = Blend(Color, Color.Black, ShadeAmount);
        textAppearance.TextOptions.VAlignment = VertAlignment.Center;
        textAppearance.TextOptions.Trimming = Trimming.EllipsisCharacter;
        textAppearance.DrawString(cache, text, textBounds);
    }

    /// <summary>Rengi verilen oranda (0-1) diğer renge yaklaştırır.</summary>
    private static Color Blend(Color color, Color other, float amount) => Color.FromArgb(
        (int)(color.R + (other.R - color.R) * amount),
        (int)(color.G + (other.G - color.G) * amount),
        (int)(color.B + (other.B - color.B) * amount));
}
