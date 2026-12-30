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

public sealed class PatientService : PersonService<Patient, PatientInput>, IPatientService
{
    private readonly IPatientRepository _patients;

    public PatientService(
        IPatientRepository patients,
        IAppointmentRepository appointments,
        IUserSession session,
        ILogger<PatientService> logger)
        : base(patients, appointments, session, logger)
    {
        _patients = patients;
    }

    protected override string RecordName => "Hasta kaydı";

    protected override Permission ManagePermission => Permission.ManagePatients;

    protected override Permission? ViewPermission => Permission.ManagePatients;

    public Task<OperationResult<IReadOnlyList<Patient>>> SearchAsync(
        string? text, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ViewPermission, () => string.IsNullOrWhiteSpace(text)
            ? _patients.GetAllAsync(cancellationToken: cancellationToken)
            : _patients.SearchAsync(text, cancellationToken));

    public Task<OperationResult<IReadOnlyList<Appointment>>> GetHistoryAsync(
        int patientId, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.Examine, async () =>
        {
            IReadOnlyList<Appointment> history =
                await Appointments.GetPatientHistoryAsync(patientId, cancellationToken);

            // Doktor, yalnızca kendisine randevusu olan hastaların geçmişini görebilir.
            return Session.Current?.DoctorId is not { } doctorId
                   || history.Any(appointment => appointment.DoctorId == doctorId)
                ? history
                : throw new AccessDeniedException("Yalnızca kendi hastalarınızın geçmişini görebilirsiniz.");
        });

    protected override Patient CreateEntity(PatientInput input) =>
        new(input.FirstName, input.LastName, input.IdentityNumber, input.Phone, RequireBirthDate(input), input.Gender)
        {
            Email = input.Email,
            BloodType = input.BloodType,
            Address = input.Address
        };

    protected override void ApplyChanges(Patient entity, PatientInput input)
    {
        base.ApplyChanges(entity, input);
        entity.BirthDate = RequireBirthDate(input);
        entity.Gender = input.Gender;
        entity.BloodType = input.BloodType;
        entity.Address = input.Address;
    }

    protected override Task<int> CountOpenAppointmentsAsync(int personId, CancellationToken cancellationToken) =>
        Appointments.CountAsync(
            appointment => appointment.PatientId == personId && appointment.Status == AppointmentStatus.Scheduled,
            cancellationToken);

    protected override Task<bool> HasHistoryAsync(Patient entity, CancellationToken cancellationToken) =>
        Appointments.AnyAsync(appointment => appointment.PatientId == entity.Id, cancellationToken);

    private static DateTime RequireBirthDate(PatientInput input) =>
        input.BirthDate ?? throw new BusinessRuleException("Doğum tarihi seçilmelidir.", nameof(input.BirthDate));
}
