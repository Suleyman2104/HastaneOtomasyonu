using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Security;

/// <summary>Rollerin yetkileri tek yerde tanımlanır; hem servisler hem ekranlar bu tabloyu kullanır.</summary>
public static class RolePermissions
{
    private static readonly Dictionary<UserRole, HashSet<Permission>> Table = new()
    {
        [UserRole.Administrator] = [.. Enum.GetValues<Permission>()],
        [UserRole.Receptionist] =
        [
            Permission.ViewStatistics,
            Permission.ManagePatients,
            Permission.ManageAppointments,
            Permission.UseAiAssistant
        ],
        [UserRole.Doctor] =
        [
            Permission.Examine,
            Permission.UseAiAssistant
        ]
    };

    /// <summary>Üye olurken seçilebilen roller. Yönetici hesabını yalnızca başka bir yönetici açabilir.</summary>
    public static IReadOnlyList<UserRole> RegistrationRoles { get; } = [UserRole.Doctor, UserRole.Receptionist];

    public static bool Allows(UserRole role, Permission permission) =>
        Table.TryGetValue(role, out HashSet<Permission>? permissions) && permissions.Contains(permission);
}
