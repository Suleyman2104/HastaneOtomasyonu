using HospitalAutomation.DataAccess;
using HospitalAutomation.DataAccess.Seeding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalAutomation.Business;

/// <summary>Arayüzün, alt katmanları tanımadan uygulamayı kurmasını sağlar.</summary>
public static class BusinessRegistration
{
    public static IServiceCollection AddHospitalAutomation(
        this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(DataAccessRegistration.ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"appsettings.json içinde \"ConnectionStrings:{DataAccessRegistration.ConnectionStringName}\" değeri bulunamadı.");
        }

        return services.AddDataAccess(connectionString);
    }

    /// <summary>Veritabanını açılışa hazırlar; ilk çalıştırmada oluşturur ve örnek kayıtları ekler.</summary>
    public static async Task InitializeDatabaseAsync(
        this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using AsyncServiceScope scope = services.CreateAsyncScope();
        await scope.ServiceProvider
            .GetRequiredService<IDatabaseInitializer>()
            .InitializeAsync(cancellationToken);
    }
}
