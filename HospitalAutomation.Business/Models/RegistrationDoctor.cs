namespace HospitalAutomation.Business.Models;

/// <summary>
/// Üye olurken seçilebilen doktor. Liste giriş yapılmadan göründüğü için kimlik ve iletişim bilgilerini içermez.
/// </summary>
public sealed record RegistrationDoctor(int Id, string Name, string? DepartmentName);
