using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Security;

/// <summary>Oturumu açık olan kullanıcı. Parola özeti gibi gizli bilgileri taşımaz.</summary>
/// <param name="DoctorId">Doktor hesaplarında bağlı doktorun kimliği, diğerlerinde <c>null</c>.</param>
public sealed record SignedInUser(int Id, string Username, string FullName, UserRole Role, int? DoctorId)
{
    internal static SignedInUser From(User user) =>
        new(user.Id, user.Username, user.FullName, user.Role, user.DoctorId);
}
