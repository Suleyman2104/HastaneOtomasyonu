using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Entities.Enums;

public enum AppointmentStatus
{
    [Display(Name = "Planlandı")] Scheduled = 1,
    [Display(Name = "Tamamlandı")] Completed = 2,
    [Display(Name = "İptal Edildi")] Cancelled = 3,
    [Display(Name = "Hasta Gelmedi")] NoShow = 4
}
