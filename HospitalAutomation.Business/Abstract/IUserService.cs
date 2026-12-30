using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Abstract;

/// <summary>Kullanıcı hesaplarının yönetimi; yalnızca yöneticiler kullanabilir.</summary>
public interface IUserService : ICrudService<User, UserInput>
{
}
