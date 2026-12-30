namespace HospitalAutomation.DataAccess.Configurations;

/// <summary>
/// Benzersizlik kurallarının veritabanındaki adları. Kural ihlal edildiğinde
/// hangi mesajın gösterileceği bu adlardan bulunur.
/// </summary>
internal static class IndexNames
{
    public const string DepartmentName = "UX_Departments_Name";
    public const string DoctorIdentityNumber = "UX_Doctors_IdentityNumber";
    public const string PatientIdentityNumber = "UX_Patients_IdentityNumber";
    public const string DoctorAppointmentSlot = "UX_Appointments_DoctorId_AppointmentDate";
    public const string Username = "UX_Users_Username";
    public const string UserDoctor = "UX_Users_DoctorId";
}
