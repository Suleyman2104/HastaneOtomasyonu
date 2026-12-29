using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Models;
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
        Grid.AddColumn("Ad soyad", patient => patient.FullName, 180);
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
                CanExecute = () => SelectedRow is not null
            });
    }

    public override string Title => "Hastalar";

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

    private async Task ShowHistoryAsync()
    {
        if (SelectedRow is not { } patient)
        {
            return;
        }

        OperationResult<IReadOnlyList<Appointment>> history =
            await Services.RunAsync((IPatientService service) => service.GetHistoryAsync(patient.Id));

        if (!history.IsSuccess)
        {
            Messages.ShowError(this, history.ErrorMessage);
            return;
        }

        using var report = new PatientHistoryReport(patient, history.Value);
        report.ShowPreview(this);
    }
}
