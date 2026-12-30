using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

public sealed class DoctorModule : CrudModule<IDoctorService, Doctor, DoctorInput>
{
    public DoctorModule(ServiceRunner services) : base(services)
    {
        Grid.AddPersonColumn("Ad soyad", doctor => doctor.FullName, _ => Avatars.Doctor, 200);
        Grid.AddColumn("Unvan", doctor => doctor.Title.GetDisplayName(), 90);
        Grid.AddBadgeColumn(
            "Bölüm", doctor => doctor.Department?.Name, doctor => Badge.ForDepartment(doctor.Department), 230);
        Grid.AddColumn("Oda", doctor => doctor.RoomNumber, 60);
        Grid.AddColumn("Telefon", doctor => doctor.Phone, 110);
        Grid.AddColumn("E-posta", doctor => doctor.Email, 220);
        AddStatusColumn();
    }

    public override string Title => "Doktorlar";

    public override ModuleTheme Theme => ModuleTheme.Doctors;

    public override Permission? RequiredPermission => Permission.ManageDoctors;

    protected override string Description
    {
        get
        {
            int departments = Grid.Rows
                .Where(doctor => doctor.IsActive).Select(doctor => doctor.DepartmentId).Distinct().Count();
            return $"{ActiveCount} doktor, {departments} bölümde görev yapıyor";
        }
    }

    protected override CrudDialog<IDoctorService, Doctor, DoctorInput> CreateDialog(Doctor? entity) =>
        new DoctorDialog(Services, entity);
}
