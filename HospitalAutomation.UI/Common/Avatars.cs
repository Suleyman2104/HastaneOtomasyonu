using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.UI.Common;

/// <summary>Kişilerin listelerde ve şeritte görünen küçük çizimlerinin adları.</summary>
public static class Avatars
{
    public const string Doctor = "avatar-doctor";

    public static string For(Patient patient) => patient.Gender switch
    {
        Gender.Female => "avatar-woman",
        Gender.Male => "avatar-man",
        _ => "avatar-person"
    };

    public static string For(UserRole role) => role switch
    {
        UserRole.Administrator => "avatar-administrator",
        UserRole.Receptionist => "avatar-reception",
        _ => Doctor
    };
}
