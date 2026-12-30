using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Ai;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Business.Services;
using HospitalAutomation.DataAccess;
using HospitalAutomation.DataAccess.Seeding;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalAutomation.Business;

/// <summary>Arayüzün, alt katmanları tanımadan uygulamayı kurmasını sağlar.</summary>
public static class BusinessRegistration
{
    private static readonly TimeSpan AiRequestTimeout = TimeSpan.FromSeconds(60);

    public static IServiceCollection AddHospitalAutomation(
        this IServiceCollection services, IConfiguration configuration)
    {
        string? connectionString = configuration.GetConnectionString(DataAccessRegistration.ConnectionStringName);
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"appsettings.json içinde \"ConnectionStrings:{DataAccessRegistration.ConnectionStringName}\" değeri bulunamadı.");
        }

        services.AddDataAccess(connectionString);
        services.AddLogging();
        services.AddSingleton(TimeProvider.System);

        // Oturum, işlem başına açılan kapsamlardan bağımsız olarak uygulama boyunca yaşar.
        services.AddSingleton<UserSession>();
        services.AddSingleton<IUserSession>(provider => provider.GetRequiredService<UserSession>());
        services.AddScoped<IAuthenticationService, AuthenticationService>();
        services.AddScoped<IUserService, UserService>();

        services.AddScoped<IDepartmentService, DepartmentService>();
        services.AddScoped<IDoctorService, DoctorService>();
        services.AddScoped<IPatientService, PatientService>();
        services.AddScoped<IAppointmentService, AppointmentService>();
        services.AddScoped<IExaminationService, ExaminationService>();
        services.AddScoped<IStatisticsService, StatisticsService>();

        return services.AddAiAssistant(configuration);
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

    private static IServiceCollection AddAiAssistant(this IServiceCollection services, IConfiguration configuration)
    {
        GeminiOptions options =
            configuration.GetSection(GeminiOptions.SectionName).Get<GeminiOptions>() ?? new GeminiOptions();
        if (!options.HasApiKey)
        {
            options.ApiKey = configuration[GeminiOptions.ApiKeyEnvironmentVariable] ?? string.Empty;
        }

        if (!Uri.TryCreate(options.BaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out Uri? baseAddress))
        {
            throw new InvalidOperationException(
                $"appsettings.json içindeki \"{GeminiOptions.SectionName}:BaseUrl\" geçerli bir adres değil.");
        }

        services.AddSingleton(options);
        services.AddScoped<IAiAssistantService, AiAssistantService>();
        services
            .AddHttpClient<ITextGenerator, GeminiTextGenerator>(client =>
            {
                client.BaseAddress = baseAddress;
                client.Timeout = AiRequestTimeout;
            })
            .RedactLoggedHeaders([GeminiTextGenerator.ApiKeyHeader]);

        return services;
    }
}
