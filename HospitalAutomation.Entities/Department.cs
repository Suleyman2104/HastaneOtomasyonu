using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Validation;

namespace HospitalAutomation.Entities;

/// <summary>Hastanedeki bir poliklinik (bölüm).</summary>
public class Department : BaseEntity
{
    private readonly List<Doctor> _doctors = [];
    private string _name = string.Empty;
    private string? _description;

    private Department()
    {
    }

    public Department(string name, string? description = null)
    {
        Name = name;
        Description = description;
    }

    public string Name
    {
        get => _name;
        set => _name = Guard.RequiredText(value, "Bölüm adı", EntityLimits.DepartmentNameMax);
    }

    public string? Description
    {
        get => _description;
        set => _description = Guard.OptionalText(value, "Açıklama", EntityLimits.DepartmentDescriptionMax);
    }

    public IReadOnlyCollection<Doctor> Doctors => _doctors;

    public override string DisplayName => Name;
}
