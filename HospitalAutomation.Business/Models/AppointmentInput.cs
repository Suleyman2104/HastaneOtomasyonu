namespace HospitalAutomation.Business.Models;

/// <summary>Randevu formundan gelen bilgiler.</summary>
public sealed record AppointmentInput
{
    public int PatientId { get; init; }

    public int DoctorId { get; init; }

    public DateTime AppointmentDate { get; init; }

    public string? Complaint { get; init; }
}
