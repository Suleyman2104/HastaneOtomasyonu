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

public sealed class DoctorService : PersonService<Doctor, DoctorInput>, IDoctorService
{
    private readonly IDoctorRepository _doctors;
    private readonly IRepository<Department> _departments;
    private readonly IUserRepository _users;

    public DoctorService(
        IDoctorRepository doctors,
        IRepository<Department> departments,
        IAppointmentRepository appointments,
        IUserRepository users,
        IUserSession session,
        ILogger<DoctorService> logger)
        : base(doctors, appointments, session, logger)
    {
        _doctors = doctors;
        _departments = departments;
        _users = users;
    }

    protected override string RecordName => "Doktor kaydı";

    protected override Permission ManagePermission => Permission.ManageDoctors;

    public Task<OperationResult<IReadOnlyList<Doctor>>> GetByDepartmentAsync(
        int departmentId, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ViewPermission, () => _doctors.GetByDepartmentAsync(departmentId, cancellationToken));

    protected override Doctor CreateEntity(DoctorInput input) =>
        new(input.FirstName, input.LastName, input.IdentityNumber, input.Phone, input.Title, input.DepartmentId)
        {
            Email = input.Email,
            RoomNumber = input.RoomNumber
        };

    protected override void ApplyChanges(Doctor entity, DoctorInput input)
    {
        base.ApplyChanges(entity, input);
        entity.Title = input.Title;
        entity.DepartmentId = input.DepartmentId;
        entity.RoomNumber = input.RoomNumber;
    }

    protected override async Task CheckRulesAsync(Doctor entity, CancellationToken cancellationToken)
    {
        await base.CheckRulesAsync(entity, cancellationToken);

        if (!await _departments.AnyAsync(
                department => department.Id == entity.DepartmentId && department.IsActive, cancellationToken))
        {
            throw new BusinessRuleException(
                "Seçilen bölüm bulunamadı veya pasif durumda.", nameof(entity.DepartmentId));
        }
    }

    protected override Task<int> CountOpenAppointmentsAsync(int personId, CancellationToken cancellationToken) =>
        Appointments.CountAsync(
            appointment => appointment.DoctorId == personId && appointment.Status == AppointmentStatus.Scheduled,
            cancellationToken);

    /// <summary>Kullanıcı hesabı olan doktor da silinmez, pasife alınır; böylece hesabıyla giriş yapamaz.</summary>
    protected override async Task<bool> HasHistoryAsync(Doctor entity, CancellationToken cancellationToken) =>
        await Appointments.AnyAsync(appointment => appointment.DoctorId == entity.Id, cancellationToken)
        || await _users.AnyAsync(user => user.DoctorId == entity.Id, cancellationToken);
}
