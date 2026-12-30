using System.Drawing.Drawing2D;
using DevExpress.Utils.Svg;

namespace HospitalAutomation.UI.Common;

/// <summary>
/// Uygulamaya gömülü çizimler (Assets/Drawings). Çizimler vektörel olduğu için her ekran ölçeğinde nettir;
/// aynı boyutta bir kez hazırlanıp yeniden kullanılır.
/// </summary>
public static class Drawings
{
    private static readonly Dictionary<string, SvgImage> Images = [];
    private static readonly Dictionary<(string Name, Size Size, int RightGap), Image> Rendered = [];

    public static SvgImage Get(string name)
    {
        if (!Images.TryGetValue(name, out SvgImage? image))
        {
            image = SvgImage.FromResources($"HospitalAutomation.UI.Assets.Drawings.{name}.svg", typeof(Drawings).Assembly);
            Images.Add(name, image);
        }

        return image;
    }

    /// <summary>Çizimi istenen boyutta resme dönüştürür. Dönen resim paylaşıldığı için Dispose edilmemelidir.</summary>
    /// <param name="name">Çizim dosyasının uzantısız adı.</param>
    /// <param name="size">Çizimin piksel boyutu.</param>
    /// <param name="rightGap">Resmin sağında bırakılacak boşluk; çizimin yanına yazı gelecekse kullanılır.</param>
    public static Image Render(string name, Size size, int rightGap = 0)
    {
        if (!Rendered.TryGetValue((name, size, rightGap), out Image? image))
        {
            image = Draw(Get(name), size, rightGap);
            Rendered.Add((name, size, rightGap), image);
        }

        return image;
    }

    /// <summary>Çizim önce büyük hazırlanıp küçültülür; böylece ince kenarlar tırtıklı görünmez.</summary>
    private static Bitmap Draw(SvgImage svg, Size size, int rightGap)
    {
        const int Oversampling = 3;
        var largeSize = new Size(size.Width * Oversampling, size.Height * Oversampling);
        using Image large = SvgBitmap.Create(svg).Render(largeSize, null);

        var image = new Bitmap(size.Width + rightGap, size.Height);
        using Graphics graphics = Graphics.FromImage(image);
        graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        graphics.DrawImage(large, new Rectangle(Point.Empty, size));
        return image;
    }
}
