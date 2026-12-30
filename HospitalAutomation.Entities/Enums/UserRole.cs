using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Entities.Enums;

/// <summary>Kullanıcının görevi. Hangi ekranları ve işlemleri kullanabileceğini belirler.</summary>
public enum UserRole
{
    [Display(Name = "Yönetici")] Administrator = 1,
    [Display(Name = "Danışma")] Receptionist = 2,
    [Display(Name = "Doktor")] Doctor = 3
}
