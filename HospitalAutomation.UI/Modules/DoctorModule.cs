using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;

namespace HospitalAutomation.UI.Modules;

public sealed class DoctorModule : CrudModule<IDoctorService, Doctor, DoctorInput>
{
    public DoctorModule(ServiceRunner services) : base(services)
    {
        Grid.AddColumn("Unvan", doctor => doctor.Title.GetDisplayName(), 90);
        Grid.AddColumn("Ad soyad", doctor => doctor.FullName, 180);
        Grid.AddColumn("Bölüm", doctor => doctor.Department?.Name, 200);
        Grid.AddColumn("Oda", doctor => doctor.RoomNumber, 60);
        Grid.AddColumn("Telefon", doctor => doctor.Phone, 110);
        Grid.AddColumn("E-posta", doctor => doctor.Email, 220);
        AddStatusColumn();
    }

    public override string Title => "Doktorlar";

    protected override CrudDialog<IDoctorService, Doctor, DoctorInput> CreateDialog(Doctor? entity) =>
        new DoctorDialog(Services, entity);
}
