using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Business.Models;

/// <summary>Şikâyetin aciliyet düzeyi.</summary>
public enum UrgencyLevel
{
    [Display(Name = "Düşük")] Low = 1,
    [Display(Name = "Orta")] Medium = 2,
    [Display(Name = "Yüksek")] High = 3,
    [Display(Name = "Acil")] Emergency = 4
}
