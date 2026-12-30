using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Entities;

namespace HospitalAutomation.Business.Security;

/// <summary>Masaüstü uygulamasında aynı anda tek kullanıcı çalıştığı için oturum bellekte tek nesnedir.</summary>
internal sealed class UserSession : IUserSession
{
    public SignedInUser? Current { get; private set; }

    public bool Can(Permission permission) =>
        Current is { } user && RolePermissions.Allows(user.Role, permission);

    public void Demand(Permission permission)
    {
        DemandSignedIn();
        if (!Can(permission))
        {
            throw new AccessDeniedException("Bu işlem için yetkiniz yok.");
        }
    }

    public SignedInUser DemandSignedIn() =>
        Current ?? throw new AccessDeniedException("Bu işlem için önce giriş yapmalısınız.");

    public void EnsureOwnAppointment(Appointment appointment)
    {
        if (DemandSignedIn().DoctorId is { } doctorId && doctorId != appointment.DoctorId)
        {
            throw new AccessDeniedException("Bu randevu başka bir doktora ait.");
        }
    }

    public void Start(SignedInUser user) => Current = user;

    public void End() => Current = null;
}
