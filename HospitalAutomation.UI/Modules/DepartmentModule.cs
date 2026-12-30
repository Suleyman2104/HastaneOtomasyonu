using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

public sealed class DepartmentModule : CrudModule<IDepartmentService, Department, DepartmentInput>
{
    public DepartmentModule(ServiceRunner services) : base(services)
    {
        Grid.AddBadgeColumn("Bölüm", department => department.Name, Badge.ForDepartment, 230);
        Grid.AddColumn("Açıklama", department => department.Description, 520);
        Grid.AddColumn("Eklenme", department => department.CreatedAt, 90, "dd.MM.yyyy");
        AddStatusColumn();
    }

    public override string Title => "Bölümler";

    public override ModuleTheme Theme => ModuleTheme.Departments;

    public override Permission? RequiredPermission => Permission.ManageDepartments;

    protected override string Description => $"Hastanede {ActiveCount} bölüm hizmet veriyor";

    protected override CrudDialog<IDepartmentService, Department, DepartmentInput> CreateDialog(Department? entity) =>
        new DepartmentDialog(Services, entity);
}
