namespace HospitalAutomation.Business.Security;

/// <summary>Uygulamada yetki gerektiren işler.</summary>
public enum Permission
{
    ViewStatistics,
    ManagePatients,
    ManageAppointments,

    /// <summary>Muayene kaydı ve reçete yazma, hastanın tıbbi geçmişini görme.</summary>
    Examine,

    UseAiAssistant,
    ManageDoctors,
    ManageDepartments,
    ManageUsers
}
