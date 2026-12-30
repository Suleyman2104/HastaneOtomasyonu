using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities.Enums;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

public sealed class StatisticsService : SecuredService, IStatisticsService
{
    private readonly IAppointmentRepository _appointments;
    private readonly IPatientRepository _patients;
    private readonly IDoctorRepository _doctors;
    private readonly TimeProvider _timeProvider;

    public StatisticsService(
        IAppointmentRepository appointments,
        IPatientRepository patients,
        IDoctorRepository doctors,
        TimeProvider timeProvider,
        IUserSession session,
        ILogger<StatisticsService> logger)
        : base(session, logger)
    {
        _appointments = appointments;
        _patients = patients;
        _doctors = doctors;
        _timeProvider = timeProvider;
    }

    public Task<OperationResult<DashboardSummary>> GetDashboardAsync(
        DateTime from, DateTime to, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ViewStatistics, async () =>
        {
            DateRange.EnsureValid(from, to);
            DateTime start = from.Date;
            DateTime end = to.Date.AddDays(1);
            DateTime now = _timeProvider.GetLocalNow().DateTime;
            DateTime today = now.Date;
            DateTime tomorrow = today.AddDays(1);

            IReadOnlyDictionary<DateTime, int> countsByDay =
                await _appointments.CountByDayAsync(start, end, cancellationToken);

            return new DashboardSummary(
                await _patients.CountAsync(patient => patient.IsActive, cancellationToken),
                await _doctors.CountAsync(doctor => doctor.IsActive, cancellationToken),
                await _appointments.CountAsync(
                    appointment => appointment.AppointmentDate >= today && appointment.AppointmentDate < tomorrow
                                   && appointment.Status != AppointmentStatus.Cancelled, cancellationToken),
                await _appointments.CountAsync(
                    appointment => appointment.AppointmentDate > now
                                   && appointment.Status == AppointmentStatus.Scheduled, cancellationToken),
                await _appointments.CountByDepartmentAsync(start, end, cancellationToken),
                await _appointments.CountByStatusAsync(start, end, cancellationToken),
                FillMissingDays(countsByDay, start, end));
        });

    /// <summary>Randevusu olmayan günleri 0 olarak ekler; aksi hâlde grafikte boşluklar atlanmış görünür.</summary>
    private static SortedDictionary<DateTime, int> FillMissingDays(
        IReadOnlyDictionary<DateTime, int> counts, DateTime start, DateTime end)
    {
        var result = new SortedDictionary<DateTime, int>();
        for (DateTime day = start; day < end; day = day.AddDays(1))
        {
            result[day] = counts.GetValueOrDefault(day);
        }

        return result;
    }
}
