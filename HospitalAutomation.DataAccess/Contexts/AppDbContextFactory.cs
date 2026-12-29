using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace HospitalAutomation.DataAccess.Contexts;

/// <summary>
/// "dotnet ef" komutlarının (migration ekleme vb.) kullandığı fabrika.
/// Bağlantı dizesini arayüz projesindeki appsettings.json dosyasından veya ortam değişkeninden okur.
/// </summary>
internal sealed class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    private const string SettingsPath = "HospitalAutomation.UI/appsettings.json";

    public AppDbContext CreateDbContext(string[] args)
    {
        var configuration = new ConfigurationBuilder();
        if (FindSettingsFile() is { } settingsFile)
        {
            configuration.AddJsonFile(settingsFile, optional: false);
        }

        string connectionString = configuration
            .AddEnvironmentVariables()
            .Build()
            .GetConnectionString(DataAccessRegistration.ConnectionStringName)
            ?? throw new InvalidOperationException(
                $"Bağlantı dizesi bulunamadı. {SettingsPath} dosyasını appsettings.example.json şablonundan oluşturunuz.");

        DbContextOptions<AppDbContext> options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new AppDbContext(options);
    }

    /// <summary>Komut hangi klasörde çalıştırılırsa çalıştırılsın, yukarı doğru çıkarak dosyayı arar.</summary>
    private static string? FindSettingsFile()
    {
        for (DirectoryInfo? directory = new(Directory.GetCurrentDirectory());
             directory is not null;
             directory = directory.Parent)
        {
            string candidate = Path.Combine(directory.FullName, SettingsPath);
            if (File.Exists(candidate))
            {
                return candidate;
            }
        }

        return null;
    }
}
