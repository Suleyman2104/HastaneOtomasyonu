using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Models;

/// <summary>Doktor formundan gelen bilgiler.</summary>
public sealed record DoctorInput : PersonInput
{
    public DoctorTitle Title { get; init; } = DoctorTitle.Practitioner;

    public int DepartmentId { get; init; }

    public string? RoomNumber { get; init; }
}
