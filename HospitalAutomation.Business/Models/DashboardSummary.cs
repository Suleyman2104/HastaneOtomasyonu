using HospitalAutomation.Entities.Enums;

namespace HospitalAutomation.Business.Models;

/// <summary>İstatistik ekranında gösterilen sayılar.</summary>
public sealed record DashboardSummary(
    int PatientCount,
    int DoctorCount,
    int TodayAppointmentCount,
    int UpcomingAppointmentCount,
    IReadOnlyDictionary<string, int> AppointmentsByDepartment,
    IReadOnlyDictionary<AppointmentStatus, int> AppointmentsByStatus,
    IReadOnlyDictionary<DateTime, int> AppointmentsByDay);
