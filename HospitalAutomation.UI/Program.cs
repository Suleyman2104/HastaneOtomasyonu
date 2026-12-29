using System.Globalization;
using System.IO;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraSplashScreen;
using HospitalAutomation.Business;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Modules;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.UI;

public static class Program
{
    [STAThread]
    private static void Main()
    {
        ConfigureApplication();
        Application.ThreadException += (_, e) => ShowUnexpectedError(e.Exception);

        using ServiceProvider? services = TryStartServices();
        if (services is not null)
        {
            Application.Run(services.GetRequiredService<MainForm>());
        }
    }

    /// <summary>Dil, tema ve DevExpress metinlerini ayarlar. İlk pencere açılmadan önce çağrılmalıdır.</summary>
    public static void ConfigureApplication()
    {
        // Tarihler her yerde iki haneli gün ve ay ile gösterilir (01.05.1990)
        var culture = new CultureInfo("tr-TR");
        culture.DateTimeFormat.ShortDatePattern = "dd.MM.yyyy";
        CultureInfo.CurrentCulture = CultureInfo.DefaultThreadCurrentCulture = culture;
        CultureInfo.CurrentUICulture = CultureInfo.DefaultThreadCurrentUICulture = culture;

        ApplicationConfiguration.Initialize();
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI);
        WindowsFormsSettings.DefaultFont = new Font("Segoe UI", 9F);

        // Sekme değişince şerit düğmeleri solarak değil, hemen görünsün
        WindowsFormsSettings.AnimationMode = AnimationMode.DisableAll;
        TurkishLocalization.Apply();
    }

    /// <summary>İş katmanını ve ekranları kaydeder. Modüller şeritte buradaki sırayla görünür.</summary>
    public static IServiceCollection AddUserInterface(this IServiceCollection services) => services
        .AddSingleton<ServiceRunner>()
        .AddSingleton<ModuleControl, DashboardModule>()
        .AddSingleton<ModuleControl, AppointmentModule>()
        .AddSingleton<ModuleControl, PatientModule>()
        .AddSingleton<ModuleControl, DoctorModule>()
        .AddSingleton<ModuleControl, DepartmentModule>()
        .AddSingleton<ModuleControl, AiAssistantModule>()
        .AddSingleton<MainForm>();

    /// <summary>Ayarları okur ve veritabanını hazırlar. Başarısız olursa nedenini gösterir ve <c>null</c> döner.</summary>
    private static ServiceProvider? TryStartServices()
    {
        ServiceProvider? services = null;
        string error;

        SplashScreenManager.ShowFluentSplashScreen(
            title: Messages.ApplicationName,
            subtitle: "Randevu, muayene ve hasta takibi",
            leftFooter: "Nesne Tabanlı Programlama dönem projesi",
            rightFooter: "Veritabanı hazırlanıyor...");
        try
        {
            IConfiguration configuration = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false)
                .AddEnvironmentVariables()
                .Build();

            services = new ServiceCollection()
                .AddHospitalAutomation(configuration)
                .AddLogging(logging => logging.AddDebug())
                .AddUserInterface()
                .BuildServiceProvider();

            Task.Run(() => services.InitializeDatabaseAsync()).GetAwaiter().GetResult();
            return services;
        }
        catch (FileNotFoundException)
        {
            error = "appsettings.json dosyası bulunamadı.\n\n" +
                    "HospitalAutomation.UI klasöründeki appsettings.example.json dosyasını appsettings.json adıyla " +
                    "kopyalayıp kendi bilgilerinizle doldurunuz.";
        }
        catch (Exception exception)
        {
            error = "Uygulama başlatılamadı. Veritabanı sunucusunun çalıştığını ve appsettings.json içindeki " +
                    $"bağlantı bilgisini kontrol ediniz.\n\nAyrıntı: {exception.Message}";
        }
        finally
        {
            SplashScreenManager.CloseForm(throwExceptionIfAlreadyClosed: false);
        }

        services?.Dispose();
        Messages.ShowError(null, error);
        return null;
    }

    /// <summary>Ekranlarda beklenmeyen bir hata olursa uygulama kapanmaz; kullanıcı bilgilendirilir.</summary>
    private static void ShowUnexpectedError(Exception exception)
    {
        System.Diagnostics.Debug.WriteLine(exception);
        Messages.ShowError(Form.ActiveForm, $"Beklenmeyen bir hata oluştu. İşlem tamamlanmamış olabilir.\n\nAyrıntı: {exception.Message}");
    }
}
