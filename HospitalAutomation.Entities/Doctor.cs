using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>Bir bölümde görev yapan doktor.</summary>
public class Doctor : Person
{
    private readonly List<Appointment> _appointments = [];
    private DoctorTitle _title = DoctorTitle.Practitioner;
    private int _departmentId;
    private string? _roomNumber;

    private Doctor()
    {
    }

    public Doctor(
        string firstName,
        string lastName,
        string identityNumber,
        string phone,
        DoctorTitle title,
        int departmentId)
        : base(firstName, lastName, identityNumber, phone)
    {
        Title = title;
        DepartmentId = departmentId;
    }

    public DoctorTitle Title
    {
        get => _title;
        set => _title = Guard.DefinedEnum(value, "Unvan");
    }

    public int DepartmentId
    {
        get => _departmentId;
        set => _departmentId = Guard.RequiredReference(value, "Bölüm");
    }

    /// <summary>Muayene odası, ör. "B-204".</summary>
    public string? RoomNumber
    {
        get => _roomNumber;
        set => _roomNumber = Guard.OptionalText(value, "Oda numarası", EntityLimits.RoomNumberMax);
    }

    public Department? Department { get; private set; }

    public IReadOnlyCollection<Appointment> Appointments => _appointments;

    /// <summary>Doktorlar unvanlarıyla birlikte gösterilir: "Uzm. Dr. Ayşe Yılmaz".</summary>
    public override string DisplayName => $"{Title.GetDisplayName()} {FullName}";
}
