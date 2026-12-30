using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Security;

/// <summary>Uygulamada o an oturumu açık olan kullanıcı ve yetkileri.</summary>
public interface IUserSession
{
    /// <summary>Oturum açılmamışsa <c>null</c>.</summary>
    SignedInUser? Current { get; }

    bool Can(Permission permission);

    /// <exception cref="AccessDeniedException">Oturum açık değilse veya kullanıcının bu yetkisi yoksa.</exception>
    void Demand(Permission permission);

    /// <summary>Yetki aramadan, yalnızca oturumun açık olmasını şart koşar.</summary>
    /// <exception cref="AccessDeniedException">Oturum açık değilse.</exception>
    SignedInUser DemandSignedIn();

    /// <summary>Doktorların yalnızca kendi randevularına erişmesini sağlar; diğer rolleri kısıtlamaz.</summary>
    /// <exception cref="AccessDeniedException">Randevu başka bir doktora aitse.</exception>
    void EnsureOwnAppointment(Appointment appointment);
}
