using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;

namespace HospitalAutomation.Business.Abstract;

/// <summary>Giriş, çıkış ve parola işlemleri.</summary>
public interface IAuthenticationService
{
    /// <summary>Hiç kullanıcı yoksa <c>true</c> döner; bu durumda önce yönetici hesabı oluşturulmalıdır.</summary>
    Task<OperationResult<bool>> IsSetupRequiredAsync(CancellationToken cancellationToken = default);

    /// <summary>İlk yönetici hesabını oluşturur ve oturumunu açar. Kullanıcı varsa reddedilir.</summary>
    Task<OperationResult<SignedInUser>> CreateFirstAdministratorAsync(
        UserInput input, CancellationToken cancellationToken = default);

    Task<OperationResult<SignedInUser>> SignInAsync(
        string username, string password, CancellationToken cancellationToken = default);

    void SignOut();

    Task<OperationResult> ChangePasswordAsync(
        PasswordChangeInput input, CancellationToken cancellationToken = default);
}
