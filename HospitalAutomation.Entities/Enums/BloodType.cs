using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Entities.Enums;

public enum BloodType
{
    [Display(Name = "Bilinmiyor")] Unknown = 0,
    [Display(Name = "A Rh(+)")] APositive = 1,
    [Display(Name = "A Rh(-)")] ANegative = 2,
    [Display(Name = "B Rh(+)")] BPositive = 3,
    [Display(Name = "B Rh(-)")] BNegative = 4,
    [Display(Name = "AB Rh(+)")] AbPositive = 5,
    [Display(Name = "AB Rh(-)")] AbNegative = 6,
    [Display(Name = "0 Rh(+)")] ZeroPositive = 7,
    [Display(Name = "0 Rh(-)")] ZeroNegative = 8
}
