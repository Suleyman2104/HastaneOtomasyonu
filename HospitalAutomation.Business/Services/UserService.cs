using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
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

    internal static User CreateUser(UserInput input)
    {
        EnsurePassword(input);
        return new User(
            input.Username, input.FullName, PasswordHasher.Hash(input.Password!), input.Role, input.DoctorId);
    }

    protected override User CreateEntity(UserInput input) => CreateUser(input);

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
                "Bu kullanıcı adı başka bir hesapta kullanılıyor. Pasif hesapları da kontrol ediniz.", nameof(entity.Username));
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

    private static void EnsurePassword(UserInput input) => PasswordPolicy.Ensure(
        input.Password, input.PasswordConfirmation, nameof(input.Password), nameof(input.PasswordConfirmation));

    private bool IsOwnAccount(User user) => Session.Current?.Id == user.Id;
}
