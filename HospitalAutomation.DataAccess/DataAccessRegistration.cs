using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Repositories;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.DataAccess.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HospitalAutomation.DataAccess;

/// <summary>Veri erişim katmanını bağımlılık enjeksiyonuna kaydeder.</summary>
public static class DataAccessRegistration
{
    /// <summary>appsettings.json içindeki ConnectionStrings bölümünde kullanılan ad.</summary>
    public const string ConnectionStringName = "HospitalDb";

    public static IServiceCollection AddDataAccess(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

        services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
        services.AddScoped<IDoctorRepository, DoctorRepository>();
        services.AddScoped<IPatientRepository, PatientRepository>();
        services.AddScoped<IAppointmentRepository, AppointmentRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IDatabaseInitializer, DatabaseInitializer>();

        return services;
    }
}
