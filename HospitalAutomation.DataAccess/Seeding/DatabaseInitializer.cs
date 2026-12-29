using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace HospitalAutomation.DataAccess.Seeding;

internal sealed class DatabaseInitializer : IDatabaseInitializer
{
    private readonly AppDbContext _context;

    public DatabaseInitializer(AppDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.MigrateAsync(cancellationToken);

        bool hasData = await _context.Departments.AnyAsync(cancellationToken)
                       || await _context.Patients.AnyAsync(cancellationToken);
        if (!hasData)
        {
            await SeedAsync(cancellationToken);
        }
    }

    private async Task SeedAsync(CancellationToken cancellationToken)
    {
        // Yarıda kalan bir ekleme geri alınır; sonraki açılışta baştan denenir.
        await using IDbContextTransaction transaction =
            await _context.Database.BeginTransactionAsync(cancellationToken);

        List<Department> departments = SampleData.CreateDepartments();
        _context.AddRange(departments);
        await _context.SaveChangesAsync(cancellationToken);

        // Doktorlar bölümlerin, randevular da doktor ve hastaların veritabanında oluşan kimliklerini kullanır.
        List<Doctor> doctors = SampleData.CreateDoctors(departments);
        List<Patient> patients = SampleData.CreatePatients(DateTime.Today);
        _context.AddRange(doctors);
        _context.AddRange(patients);
        await _context.SaveChangesAsync(cancellationToken);

        _context.AddRange(SampleData.CreateAppointments(doctors, patients, DateTime.Today));
        await _context.SaveChangesAsync(cancellationToken);

        await transaction.CommitAsync(cancellationToken);
    }
}
