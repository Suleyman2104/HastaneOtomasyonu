using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

/// <summary>
/// Kullanıcı hesapları. Üyelik başvurusu giriş yapmadan da kullanılabilir; diğer işlemler yalnızca yöneticiye açıktır.
/// </summary>
public interface IUserService : ICrudService<User, UserInput>
{
    /// <summary>Henüz hesabı olmayan doktorlar; doktor üye olurken kendisini bu listeden seçer.</summary>
    Task<OperationResult<IReadOnlyList<RegistrationDoctor>>> GetDoctorsForRegistrationAsync(
        CancellationToken cancellationToken = default);

    /// <summary>Giriş ekranından yapılan üyelik başvurusu. Hesap, yönetici onaylayana kadar kullanılamaz.</summary>
    Task<OperationResult> RegisterAsync(UserInput input, CancellationToken cancellationToken = default);

    Task<OperationResult> ApproveAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Onay bekleyen üyelik başvurularının sayısı.</summary>
    Task<OperationResult<int>> CountPendingAsync(CancellationToken cancellationToken = default);
}
