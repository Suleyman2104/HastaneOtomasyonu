using HospitalAutomation.Entities;

namespace HospitalAutomation.DataAccess.Repositories.Abstract;

/// <summary>Kullanıcı hesaplarına özel sorgular. Listelenen hesaplar bağlı oldukları doktorla birlikte gelir.</summary>
public interface IUserRepository : IRepository<User>
{
    /// <summary>Hesabı, doktor bilgisiyle ve üzerinde değişiklik yapılabilecek şekilde getirir.</summary>
    Task<User?> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);
}
