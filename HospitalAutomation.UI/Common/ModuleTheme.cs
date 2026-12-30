using DevExpress.Utils.Svg;

namespace HospitalAutomation.UI.Common;

/// <summary>Bir ekranın rengi, simgesi ve başlık çizimi. Ekranın pencereleri de aynı temayı kullanır.</summary>
/// <param name="Name">Çizim dosyalarının adı.</param>
/// <param name="Accent">Üzerinde beyaz yazının rahat okunduğu koyu renk.</param>
/// <param name="Tint">Aynı rengin zeminlerde kullanılan açık tonu.</param>
public sealed record ModuleTheme(string Name, Color Accent, Color Tint)
{
    public static readonly ModuleTheme Dashboard = Create("dashboard", "#185FA5", "#E6F1FB");
    public static readonly ModuleTheme Appointments = Create("appointments", "#534AB7", "#EEEDFE");
    public static readonly ModuleTheme Patients = Create("patients", "#A8421D", "#FAECE7");
    public static readonly ModuleTheme Doctors = Create("doctors", "#0F6E56", "#E1F5EE");
    public static readonly ModuleTheme Departments = Create("departments", "#854F0B", "#FAEEDA");
    public static readonly ModuleTheme Assistant = Create("assistant", "#993556", "#FBEAF0");
    public static readonly ModuleTheme Users = Create("users", "#444441", "#F1EFE8");

    public SvgImage Icon => Drawings.Get(IconName);

    public string IconName => $"module-{Name}";

    private static ModuleTheme Create(string name, string accent, string tint) =>
        new(name, ColorTranslator.FromHtml(accent), ColorTranslator.FromHtml(tint));
}
