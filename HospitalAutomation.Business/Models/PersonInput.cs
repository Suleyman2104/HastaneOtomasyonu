namespace HospitalAutomation.Business.Models;

/// <summary>Doktor ve hasta formlarında ortak olan bilgiler.</summary>
public abstract record PersonInput
{
    public string FirstName { get; init; } = string.Empty;

    public string LastName { get; init; } = string.Empty;

    public string IdentityNumber { get; init; } = string.Empty;

    public string Phone { get; init; } = string.Empty;

    public string? Email { get; init; }
}
