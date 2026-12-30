using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

internal sealed class AuthenticationService : ServiceBase, IAuthenticationService
{
    private readonly IUserRepository _users;
    private readonly UserSession _session;
    private readonly TimeProvider _timeProvider;

    public AuthenticationService(
        IUserRepository users, UserSession session, TimeProvider timeProvider, ILogger<AuthenticationService> logger)
        : base(logger)
    {
        _users = users;
        _session = session;
        _timeProvider = timeProvider;
    }

    public Task<OperationResult<bool>> IsSetupRequiredAsync(CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () => !await _users.AnyAsync(_ => true, cancellationToken));

    public Task<OperationResult<SignedInUser>> CreateFirstAdministratorAsync(
        UserInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            if (await _users.AnyAsync(_ => true, cancellationToken))
            {
                throw new BusinessRuleException("Yönetici hesabı zaten oluşturulmuş. Lütfen giriş yapınız.");
            }

            User user = UserService.CreateApprovedUser(input with { Role = UserRole.Administrator, DoctorId = null });
            _users.Add(user);
            return await StartSessionAsync(user, cancellationToken);
        });

    public Task<OperationResult<SignedInUser>> SignInAsync(
        string username, string password, CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            User? user = await _users.GetByUsernameAsync(ValidationRules.NormalizeUsername(username), cancellationToken);

            // Hangisinin yanlış olduğu söylenmez; yoksa var olan kullanıcı adları denenerek bulunabilir.
            if (user is null || !PasswordHasher.Verify(password, user.PasswordHash))
            {
                throw new BusinessRuleException("Kullanıcı adı veya parola hatalı.");
            }

            if (!user.IsActive || user.Doctor is { IsActive: false })
            {
                throw new BusinessRuleException("Bu hesap pasif durumda. Lütfen yöneticinize başvurunuz.");
            }

            if (!user.IsApproved)
            {
                throw new BusinessRuleException(
                    "Üyeliğiniz henüz onaylanmadı. Yönetici onayladıktan sonra giriş yapabilirsiniz.");
            }

            return await StartSessionAsync(user, cancellationToken);
        });

    public void SignOut() => _session.End();

    public Task<OperationResult> ChangePasswordAsync(
        PasswordChangeInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(async () =>
        {
            User user = await _users.GetByIdAsync(_session.DemandSignedIn().Id, cancellationToken)
                        ?? throw new RecordNotFoundException("Kullanıcı hesabı");

            if (!PasswordHasher.Verify(input.CurrentPassword, user.PasswordHash))
            {
                throw new BusinessRuleException("Mevcut parola hatalı.", nameof(input.CurrentPassword));
            }

            PasswordPolicy.Ensure(
                input.NewPassword, input.NewPasswordConfirmation,
                nameof(input.NewPassword), nameof(input.NewPasswordConfirmation));

            user.PasswordHash = PasswordHasher.Hash(input.NewPassword);
            await _users.SaveChangesAsync(cancellationToken);
        });

    private async Task<SignedInUser> StartSessionAsync(User user, CancellationToken cancellationToken)
    {
        user.RecordLogin(_timeProvider.GetLocalNow().DateTime);
        await _users.SaveChangesAsync(cancellationToken);

        SignedInUser signedIn = SignedInUser.From(user);
        _session.Start(signedIn);
        return signedIn;
    }
}
