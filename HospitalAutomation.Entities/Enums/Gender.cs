using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Entities.Enums;

public enum Gender
{
    [Display(Name = "Belirtilmemiş")] Unspecified = 0,
    [Display(Name = "Kadın")] Female = 1,
    [Display(Name = "Erkek")] Male = 2
}
