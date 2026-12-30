using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

public sealed class AppointmentService : SecuredService, IAppointmentService
{
    private const string RecordName = "Randevu";

    private readonly IAppointmentRepository _appointments;
    private readonly IPatientRepository _patients;
    private readonly IDoctorRepository _doctors;
    private readonly TimeProvider _timeProvider;

    public AppointmentService(
        IAppointmentRepository appointments,
        IPatientRepository patients,
        IDoctorRepository doctors,
        TimeProvider timeProvider,
        IUserSession session,
        ILogger<AppointmentService> logger)
        : base(session, logger)
    {
        _appointments = appointments;
        _patients = patients;
        _doctors = doctors;
        _timeProvider = timeProvider;
    }

    private DateTime Now => _timeProvider.GetLocalNow().DateTime;

    public Task<OperationResult<IReadOnlyList<Appointment>>> GetByDateRangeAsync(
        DateTime from, DateTime to, int? doctorId = null, CancellationToken cancellationToken = default) =>
        ExecuteAsync(permission: null, () =>
        {
            DateRange.EnsureValid(from, to);

            // Doktor hangi filtreyi seçerse seçsin yalnızca kendi randevularını görür.
            return _appointments.GetByDateRangeAsync(
                from.Date, to.Date.AddDays(1), Session.Current?.DoctorId ?? doctorId, cancellationToken);
        });

    public Task<OperationResult<Appointment>> GetDetailsAsync(
        int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.Examine, async () =>
        {
            Appointment appointment = await _appointments.GetWithDetailsAsync(id, cancellationToken)
                                      ?? throw new RecordNotFoundException(RecordName);
            Session.EnsureOwnAppointment(appointment);
            return appointment;
        });

    public Task<OperationResult<IReadOnlyList<DateTime>>> GetAvailableSlotsAsync(
        int doctorId, DateTime date, CancellationToken cancellationToken = default) =>
        ExecuteAsync<IReadOnlyList<DateTime>>(Permission.ManageAppointments, async () =>
        {
            IReadOnlyList<Appointment> booked = await _appointments.GetByDateRangeAsync(
                date.Date, date.Date.AddDays(1), doctorId, cancellationToken);

            HashSet<DateTime> busySlots = booked
                .Where(appointment => appointment.Status is AppointmentStatus.Scheduled or AppointmentStatus.Completed)
                .Select(appointment => appointment.AppointmentDate)
                .ToHashSet();

            DateTime now = Now;
            return AppointmentSchedule.GetSlots(date)
                .Where(slot => slot > now && !busySlots.Contains(slot))
                .ToList();
        });

    public Task<OperationResult<Appointment>> CreateAsync(
        AppointmentInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ManageAppointments, async () =>
        {
            var appointment = new Appointment(
                input.PatientId, input.DoctorId, input.AppointmentDate, input.Complaint);
            await EnsureCanBeBookedAsync(input, excludedAppointmentId: null, cancellationToken);

            _appointments.Add(appointment);
            await _appointments.SaveChangesAsync(cancellationToken);
            return appointment;
        });

    public Task<OperationResult<Appointment>> UpdateAsync(
        int id, AppointmentInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ManageAppointments, async () =>
        {
            Appointment appointment = await FindRequiredAsync(id, cancellationToken);

            if (appointment.Status != AppointmentStatus.Scheduled)
            {
                throw new BusinessRuleException("Yalnızca planlanmış randevular düzenlenebilir.");
            }

            if (input.PatientId != appointment.PatientId)
            {
                throw new BusinessRuleException(
                    "Randevunun hastası değiştirilemez. Randevuyu iptal edip yeni randevu oluşturunuz.",
                    nameof(input.PatientId));
            }

            // Yalnızca şikâyet düzeltiliyorsa saat ve müsaitlik yeniden denetlenmez.
            if (input.AppointmentDate != appointment.AppointmentDate || input.DoctorId != appointment.DoctorId)
            {
                await EnsureCanBeBookedAsync(input, appointment.Id, cancellationToken);
                appointment.Reschedule(input.AppointmentDate, input.DoctorId);
            }

            appointment.Complaint = input.Complaint;
            await _appointments.SaveChangesAsync(cancellationToken);
            return appointment;
        });

    public Task<OperationResult> CancelAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ManageAppointments, async () =>
        {
            Appointment appointment = await FindRequiredAsync(id, cancellationToken);
            appointment.Cancel();
            await _appointments.SaveChangesAsync(cancellationToken);
        });

    public Task<OperationResult> MarkAsNoShowAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ManageAppointments, async () =>
        {
            Appointment appointment = await FindRequiredAsync(id, cancellationToken);
            if (appointment.AppointmentDate > Now)
            {
                throw new BusinessRuleException("Randevu saati gelmeden hasta \"gelmedi\" olarak işaretlenemez.");
            }

            appointment.MarkAsNoShow();
            await _appointments.SaveChangesAsync(cancellationToken);
        });

    public Task<OperationResult> DeleteAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.ManageAppointments, async () =>
        {
            Appointment appointment = await FindRequiredAsync(id, cancellationToken);
            if (appointment.Status == AppointmentStatus.Completed)
            {
                throw new BusinessRuleException(
                    "Muayenesi yapılmış randevu silinemez. Önce muayene kaydını siliniz.");
            }

            _appointments.Remove(appointment);
            await _appointments.SaveChangesAsync(cancellationToken);
        });

    private async Task EnsureCanBeBookedAsync(
        AppointmentInput input, int? excludedAppointmentId, CancellationToken cancellationToken)
    {
        EnsureValidSlot(input.AppointmentDate);

        if (!await _patients.AnyAsync(
                patient => patient.Id == input.PatientId && patient.IsActive, cancellationToken))
        {
            throw new BusinessRuleException(
                "Seçilen hasta bulunamadı veya pasif durumda.", nameof(input.PatientId));
        }

        if (!await _doctors.AnyAsync(doctor => doctor.Id == input.DoctorId && doctor.IsActive, cancellationToken))
        {
            throw new BusinessRuleException(
                "Seçilen doktor bulunamadı veya pasif durumda.", nameof(input.DoctorId));
        }

        if (await _appointments.HasDoctorConflictAsync(
                input.DoctorId, input.AppointmentDate, AppointmentSchedule.SlotDuration,
                excludedAppointmentId, cancellationToken))
        {
            throw new BusinessRuleException(
                "Doktorun bu saatte başka bir randevusu var.", nameof(input.AppointmentDate));
        }

        if (await _appointments.HasPatientConflictAsync(
                input.PatientId, input.AppointmentDate, AppointmentSchedule.SlotDuration,
                excludedAppointmentId, cancellationToken))
        {
            throw new BusinessRuleException(
                "Hastanın bu saatte başka bir randevusu var.", nameof(input.AppointmentDate));
        }
    }

    private void EnsureValidSlot(DateTime date)
    {
        if (date <= Now)
        {
            throw new BusinessRuleException(
                "Geçmiş bir tarih veya saate randevu verilemez.", nameof(AppointmentInput.AppointmentDate));
        }

        if (!AppointmentSchedule.IsWorkingDay(date))
        {
            throw new BusinessRuleException(
                "Hafta sonuna randevu verilemez.", nameof(AppointmentInput.AppointmentDate));
        }

        if (!AppointmentSchedule.GetSlots(date).Contains(date))
        {
            throw new BusinessRuleException(
                $"Randevular {AppointmentSchedule.OpeningTime:hh\\:mm} - {AppointmentSchedule.ClosingTime:hh\\:mm} " +
                $"saatleri arasında, {AppointmentSchedule.SlotDuration.TotalMinutes:0} dakikalık aralıklarla verilir.",
                nameof(AppointmentInput.AppointmentDate));
        }
    }

    private async Task<Appointment> FindRequiredAsync(int id, CancellationToken cancellationToken) =>
        await _appointments.GetByIdAsync(id, cancellationToken) ?? throw new RecordNotFoundException(RecordName);
}
