using System.IO;
using DevExpress.XtraEditors;
using HospitalAutomation.Business;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.UI;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        using ServiceProvider? services = TryStartServices();
        if (services is not null)
        {
            Application.Run(new MainForm());
        }
    }

    /// <summary>Ayarları okur ve veritabanını hazırlar. Başarısız olursa nedenini gösterir ve <c>null</c> döner.</summary>
    private static ServiceProvider? TryStartServices()
    {
        ServiceProvider? services = null;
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
                .BuildServiceProvider();

            Task.Run(() => services.InitializeDatabaseAsync()).GetAwaiter().GetResult();
            return services;
        }
        catch (FileNotFoundException)
        {
            ShowStartupError(
                "appsettings.json dosyası bulunamadı.\n\n" +
                "HospitalAutomation.UI klasöründeki appsettings.example.json dosyasını appsettings.json adıyla " +
                "kopyalayıp kendi bilgilerinizle doldurunuz.");
        }
        catch (Exception exception)
        {
            ShowStartupError(
                "Uygulama başlatılamadı. Veritabanı sunucusunun çalıştığını ve appsettings.json içindeki " +
                $"bağlantı bilgisini kontrol ediniz.\n\nAyrıntı: {exception.Message}");
        }

        services?.Dispose();
        return null;
    }

    private static void ShowStartupError(string message) =>
        XtraMessageBox.Show(message, "Hastane Otomasyonu", MessageBoxButtons.OK, MessageBoxIcon.Error);
}
