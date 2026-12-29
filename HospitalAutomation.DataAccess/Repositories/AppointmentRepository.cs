using System.Linq.Expressions;
using HospitalAutomation.DataAccess.Contexts;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using Microsoft.EntityFrameworkCore;

namespace HospitalAutomation.DataAccess.Repositories;

public sealed class AppointmentRepository : EfRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(AppDbContext context) : base(context)
    {
    }

    protected override IQueryable<Appointment> ListQuery => IncludePeople(base.ListQuery);

    public Task<Appointment?> GetWithDetailsAsync(int id, CancellationToken cancellationToken = default) =>
        IncludePeople(Entities)
            .Include(appointment => appointment.MedicalRecord!.Prescriptions)
            .SingleOrDefaultAsync(appointment => appointment.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Appointment>> GetByDateRangeAsync(
        DateTime from, DateTime to, int? doctorId = null, CancellationToken cancellationToken = default) =>
        await ListQuery
            .Where(appointment => appointment.AppointmentDate >= from && appointment.AppointmentDate < to)
            .Where(appointment => doctorId == null || appointment.DoctorId == doctorId)
            .OrderBy(appointment => appointment.AppointmentDate)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Appointment>> GetPatientHistoryAsync(
        int patientId, CancellationToken cancellationToken = default) =>
        await ListQuery
            .Include(appointment => appointment.MedicalRecord!.Prescriptions)
            .Where(appointment => appointment.PatientId == patientId)
            .OrderByDescending(appointment => appointment.AppointmentDate)
            .ToListAsync(cancellationToken);

    public Task<bool> HasDoctorConflictAsync(
        int doctorId, DateTime start, TimeSpan duration, int? excludedAppointmentId = null,
        CancellationToken cancellationToken = default) =>
        HasConflictAsync(
            appointment => appointment.DoctorId == doctorId, start, duration, excludedAppointmentId, cancellationToken);

    public Task<bool> HasPatientConflictAsync(
        int patientId, DateTime start, TimeSpan duration, int? excludedAppointmentId = null,
        CancellationToken cancellationToken = default) =>
        HasConflictAsync(
            appointment => appointment.PatientId == patientId, start, duration, excludedAppointmentId, cancellationToken);

    public Task<IReadOnlyDictionary<string, int>> CountByDepartmentAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        CountByAsync(appointment => appointment.Doctor!.Department!.Name, from, to, cancellationToken);

    public Task<IReadOnlyDictionary<AppointmentStatus, int>> CountByStatusAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        CountByAsync(appointment => appointment.Status, from, to, cancellationToken);

    public Task<IReadOnlyDictionary<DateTime, int>> CountByDayAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        CountByAsync(appointment => appointment.AppointmentDate.Date, from, to, cancellationToken);

    /// <summary>Gruplama veritabanında yapılır; randevular belleğe alınmaz.</summary>
    private async Task<IReadOnlyDictionary<TKey, int>> CountByAsync<TKey>(
        Expression<Func<Appointment, TKey>> key, DateTime from, DateTime to, CancellationToken cancellationToken)
        where TKey : notnull =>
        await Entities
            .Where(appointment => appointment.AppointmentDate >= from && appointment.AppointmentDate < to)
            .GroupBy(key)
            .Select(group => new { group.Key, Count = group.Count() })
            .ToDictionaryAsync(row => row.Key, row => row.Count, cancellationToken);

    private Task<bool> HasConflictAsync(
        Expression<Func<Appointment, bool>> owner, DateTime start, TimeSpan duration, int? excludedAppointmentId,
        CancellationToken cancellationToken)
    {
        // Eşit süreli iki randevu, başlangıçları arasında bir randevu süresinden az fark varsa çakışır.
        DateTime earliest = start - duration;
        DateTime latest = start + duration;

        return Entities
            .Where(owner)
            .Where(appointment => appointment.Status == AppointmentStatus.Scheduled
                                  || appointment.Status == AppointmentStatus.Completed)
            .Where(appointment => excludedAppointmentId == null || appointment.Id != excludedAppointmentId)
            .AnyAsync(
                appointment => appointment.AppointmentDate > earliest && appointment.AppointmentDate < latest,
                cancellationToken);
    }

    private static IQueryable<Appointment> IncludePeople(IQueryable<Appointment> query) =>
        query
            .Include(appointment => appointment.Patient)
            .Include(appointment => appointment.Doctor!.Department);
}
