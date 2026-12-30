using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;
using HospitalAutomation.UI.Dialogs;
using HospitalAutomation.UI.Reports;

namespace HospitalAutomation.UI.Modules;

public sealed class PatientModule : CrudModule<IPatientService, Patient, PatientInput>
{
    public PatientModule(ServiceRunner services) : base(services)
    {
        Grid.AddPersonColumn("Ad soyad", patient => patient.FullName, Avatars.For, 200);
        Grid.AddColumn("T.C. kimlik no", patient => patient.IdentityNumber, 110);
        Grid.AddColumn("Yaş", patient => patient.Age, 50);
        Grid.AddColumn("Cinsiyet", patient => patient.Gender.GetDisplayName(), 90);
        Grid.AddColumn("Kan grubu", patient => patient.BloodType.GetDisplayName(), 90);
        Grid.AddColumn("Telefon", patient => patient.Phone, 110);
        Grid.AddColumn("E-posta", patient => patient.Email, 200);
        AddStatusColumn();

        AddActions("Hasta",
            new ModuleAction("Randevu Ver", Icons.Appointment, CreateAppointmentAsync)
            {
                CanExecute = () => HasActiveSelection
            },
            new ModuleAction("Hasta Geçmişi", Icons.History, ShowHistoryAsync)
            {
                RequiredPermission = Permission.Examine,
                CanExecute = () => SelectedRow is not null
            });
    }

    public override string Title => "Hastalar";

    public override ModuleTheme Theme => ModuleTheme.Patients;

    public override Permission? RequiredPermission => Permission.ManagePatients;

    protected override string Description
    {
        get
        {
            int children = Grid.Rows.Count(patient => patient is { IsActive: true, Age: < 18 });
            return $"{ActiveCount} kayıtlı hasta, {children} çocuk";
        }
    }

    protected override CrudDialog<IPatientService, Patient, PatientInput> CreateDialog(Patient? entity) =>
        new PatientDialog(Services, entity);

    private Task CreateAppointmentAsync()
    {
        using var dialog = new AppointmentDialog(Services, new AppointmentDraft { PatientId = SelectedRow?.Id });
        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            Messages.ShowInfo(this, "Randevu oluşturuldu.");
        }

        return Task.CompletedTask;
    }

    private Task ShowHistoryAsync() =>
        SelectedRow is { } patient
            ? PatientHistoryReport.ShowAsync(this, Services, patient)
            : Task.CompletedTask;
}
