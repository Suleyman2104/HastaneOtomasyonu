using System.ComponentModel.DataAnnotations;

namespace HospitalAutomation.Entities.Enums;

public enum DoctorTitle
{
    [Display(Name = "Dr.")] Practitioner = 1,
    [Display(Name = "Uzm. Dr.")] Specialist = 2,
    [Display(Name = "Op. Dr.")] Surgeon = 3,
    [Display(Name = "Dr. Öğr. Üyesi")] AssistantProfessor = 4,
    [Display(Name = "Doç. Dr.")] AssociateProfessor = 5,
    [Display(Name = "Prof. Dr.")] Professor = 6
}
