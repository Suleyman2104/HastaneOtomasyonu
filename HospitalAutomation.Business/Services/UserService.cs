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

public sealed class UserService : CrudService<User, UserInput>, IUserService
{
    private readonly IDoctorRepository _doctors;

    public UserService(
        IUserRepository users, IDoctorRepository doctors, IUserSession session, ILogger<UserService> logger)
        : base(users, session, logger)
    {
        _doctors = doctors;
    }

    protected override string RecordName => "Kullanıcı hesabı";

    protected override Permission ManagePermission => Permission.ManageUsers;

    protected override Permission? ViewPermission => Permission.ManageUsers;

    public Task<OperationResult<IReadOnlyList<RegistrationDoctor>>> GetDoctorsForRegistrationAsync(
        CancellationToken cancellationToken = default) =>
        ExecuteAsync<IReadOnlyList<RegistrationDoctor>>(async () =>
        {
            IReadOnlyList<User> accounts = await Repository.GetAllAsync(includeInactive: true, cancellationToken);
            HashSet<int> takenDoctorIds = accounts.Select(user => user.DoctorId).OfType<int>().ToHashSet();

            IReadOnlyList<Doctor> doctors = await _doctors.GetAllAsync(cancellationToken: cancellationToken);
            return doctors
                .Where(doctor => !takenDoctorIds.Contains(doctor.Id))
                .Select(doctor => new RegistrationDoctor(doctor.Id, doctor.DisplayName, doctor.Department?.Name))
                .ToList();
        });

    // Başvuran kişinin henüz oturumu olmadığı için yetki aranmaz; hesap onaylanana kadar bir işe yaramaz.
    public Task<OperationResult> RegisterAsync(UserInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            if (!RolePermissions.RegistrationRoles.Contains(input.Role))
            {
                throw new BusinessRuleException("Bu rol için üye olunamaz.", nameof(input.Role));
            }

            User user = CreateUser(input with { FullName = await GetRegisteredNameAsync(input, cancellationToken) });
            await CheckRulesAsync(user, cancellationToken);

            Repository.Add(user);
            await Repository.SaveChangesAsync(cancellationToken);
        });

    public Task<OperationResult> ApproveAsync(int id, CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission, async () =>
        {
            User user = await FindRequiredAsync(id, cancellationToken);
            user.Approve();
            await Repository.SaveChangesAsync(cancellationToken);
        });

    public Task<OperationResult<int>> CountPendingAsync(CancellationToken cancellationToken = default) =>
        ExecuteAsync(ManagePermission,
            () => Repository.CountAsync(user => user.IsActive && !user.IsApproved, cancellationToken));

    /// <summary>Yöneticinin açtığı hesap ayrıca onay beklemez.</summary>
    internal static User CreateApprovedUser(UserInput input)
    {
        User user = CreateUser(input);
        user.Approve();
        return user;
    }

    protected override User CreateEntity(UserInput input) => CreateApprovedUser(input);

    protected override void ApplyChanges(User entity, UserInput input)
    {
        // Yönetici kendi rolünü bırakamadığı için uygulama hiçbir zaman yöneticisiz kalmaz.
        if (IsOwnAccount(entity) && input.Role != entity.Role)
        {
            throw new BusinessRuleException("Kendi rolünüzü değiştiremezsiniz.", nameof(input.Role));
        }

        entity.Username = input.Username;
        entity.FullName = input.FullName;
        entity.AssignRole(input.Role, input.DoctorId);

        if (!string.IsNullOrEmpty(input.Password) || !string.IsNullOrEmpty(input.PasswordConfirmation))
        {
            EnsurePassword(input);
            entity.PasswordHash = PasswordHasher.Hash(input.Password!);
        }
    }

    protected override async Task CheckRulesAsync(User entity, CancellationToken cancellationToken)
    {
        if (await Repository.AnyAsync(
                other => other.Username == entity.Username && other.Id != entity.Id, cancellationToken))
        {
            throw new BusinessRuleException(
                "Bu kullanıcı adı aktif veya pasif başka bir hesapta kullanılıyor. Başka bir ad seçiniz.", nameof(entity.Username));
        }

        if (entity.DoctorId is not { } doctorId)
        {
            return;
        }

        if (!await _doctors.AnyAsync(doctor => doctor.Id == doctorId && doctor.IsActive, cancellationToken))
        {
            throw new BusinessRuleException("Seçilen doktor bulunamadı veya pasif durumda.", nameof(entity.DoctorId));
        }

        if (await Repository.AnyAsync(
                other => other.DoctorId == doctorId && other.Id != entity.Id, cancellationToken))
        {
            throw new BusinessRuleException("Bu doktorun zaten bir kullanıcı hesabı var.", nameof(entity.DoctorId));
        }
    }

    protected override Task EnsureCanDeleteAsync(User entity, CancellationToken cancellationToken) =>
        IsOwnAccount(entity)
            ? throw new BusinessRuleException("Oturumunuz açıkken kendi hesabınızı silemezsiniz.")
            : Task.CompletedTask;

    /// <summary>Hiç kullanılmamış hesap silinir; giriş yapılmış hesap pasife alınır.</summary>
    protected override Task<bool> HasHistoryAsync(User entity, CancellationToken cancellationToken) =>
        Task.FromResult(entity.LastLoginAt is not null);

    private static User CreateUser(UserInput input)
    {
        EnsurePassword(input);
        return new User(
            input.Username, input.FullName, PasswordHasher.Hash(input.Password!), input.Role, input.DoctorId);
    }

    /// <summary>Doktorun adı yazdığı metinden değil, seçtiği doktor kaydından alınır.</summary>
    private async Task<string> GetRegisteredNameAsync(UserInput input, CancellationToken cancellationToken)
    {
        if (input.Role != UserRole.Doctor)
        {
            return input.FullName;
        }

        Doctor? doctor = input.DoctorId is { } id ? await _doctors.GetByIdAsync(id, cancellationToken) : null;
        return doctor?.FullName
               ?? throw new BusinessRuleException(
                   "Listeden adınızı seçiniz. Adınız listede yoksa yöneticinize başvurunuz.", nameof(input.DoctorId));
    }

    private static void EnsurePassword(UserInput input) => PasswordPolicy.Ensure(
        input.Password, input.PasswordConfirmation, nameof(input.Password), nameof(input.PasswordConfirmation));

    private bool IsOwnAccount(User user) => Session.Current?.Id == user.Id;
}
