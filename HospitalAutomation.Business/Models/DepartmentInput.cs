namespace HospitalAutomation.Business.Models;

/// <summary>Bölüm formundan gelen bilgiler.</summary>
public sealed record DepartmentInput
{
    public string Name { get; init; } = string.Empty;

    public string? Description { get; init; }
}
