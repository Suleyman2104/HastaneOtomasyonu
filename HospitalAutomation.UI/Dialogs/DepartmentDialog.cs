using DevExpress.XtraEditors;
using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Dialogs;

public sealed class DepartmentDialog : CrudDialog<IDepartmentService, Department, DepartmentInput>
{
    private readonly TextEdit _name = Editors.CreateText(EntityLimits.DepartmentNameMax);
    private readonly MemoEdit _description = Editors.CreateMemo(EntityLimits.DepartmentDescriptionMax);

    public DepartmentDialog(ServiceRunner services, Department? department)
        : base(services, ModuleTheme.Departments, "Bölüm", department, new Size(480, 280))
    {
        _name.Text = department?.Name;
        _description.Text = department?.Description;

        AddEditor("Bölüm adı", _name, nameof(DepartmentInput.Name));
        AddEditor("Açıklama", _description, nameof(DepartmentInput.Description));
    }

    protected override DepartmentInput ReadInput() => new()
    {
        Name = _name.Text,
        Description = _description.Text
    };
}
