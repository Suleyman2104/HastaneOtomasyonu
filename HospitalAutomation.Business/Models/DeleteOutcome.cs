namespace HospitalAutomation.Business.Models;

/// <summary>Silme isteğinin nasıl sonuçlandığı.</summary>
public enum DeleteOutcome
{
    /// <summary>Kayıt kalıcı olarak silindi.</summary>
    Deleted,

    /// <summary>Geçmiş kayıtları olduğu için silinmedi, pasife alındı.</summary>
    Deactivated
}
