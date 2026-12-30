using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.UI.Common;

namespace HospitalAutomation.UI.Reports;

/// <summary>Hastanın bilgileri ile tüm randevu, tanı ve reçete geçmişi.</summary>
public sealed class PatientHistoryReport : HospitalReport
{
    public PatientHistoryReport(Patient patient, IReadOnlyList<Appointment> history) : base("Hasta Geçmişi")
    {
        AddInfo(
            ("Hasta", patient.FullName),
            ("T.C. kimlik no", patient.IdentityNumber),
            ("Doğum tarihi", $"{patient.BirthDate:dd.MM.yyyy} ({patient.Age} yaşında)"),
            ("Cinsiyet", patient.Gender.GetDisplayName()),
            ("Kan grubu", patient.BloodType.GetDisplayName()),
            ("Telefon", patient.Phone));

        List<HistoryRow> rows = history
            .OrderByDescending(appointment => appointment.AppointmentDate)
            .Select(HistoryRow.From)
            .ToList();

        AddTable($"Randevular ({rows.Count})", rows,
            new ReportColumn("Tarih", nameof(HistoryRow.Date), 1.1),
            new ReportColumn("Doktor", nameof(HistoryRow.Doctor), 1.8),
            new ReportColumn("Durum", nameof(HistoryRow.Status), 1.1),
            new ReportColumn("Muayene", nameof(HistoryRow.Examination), 3),
            new ReportColumn("Reçete", nameof(HistoryRow.Prescriptions), 2.2));
    }

    /// <summary>Hastanın geçmişini yükler ve raporun önizlemesini açar; hasta ve randevu ekranları kullanır.</summary>
    public static async Task ShowAsync(Control owner, ServiceRunner services, Patient patient)
    {
        OperationResult<IReadOnlyList<Appointment>> history =
            await services.RunAsync((IPatientService service) => service.GetHistoryAsync(patient.Id));

        if (!history.IsSuccess)
        {
            Messages.ShowError(owner, history.ErrorMessage);
            return;
        }

        using var report = new PatientHistoryReport(patient, history.Value);
        report.ShowPreview(owner);
    }

    public sealed record HistoryRow(
        string Date, string Doctor, string Status, string Examination, string Prescriptions)
    {
        public static HistoryRow From(Appointment appointment)
        {
            MedicalRecord? record = appointment.MedicalRecord;
            string[] examination = record is null
                ? [appointment.Complaint is null ? string.Empty : $"Şikâyet: {appointment.Complaint}"]
                : [$"Tanı: {record.Diagnosis}", record.DoctorNotes, record.TreatmentPlan ?? string.Empty];

            return new HistoryRow(
                appointment.AppointmentDate.ToString("dd.MM.yyyy HH:mm"),
                string.Join(Environment.NewLine, appointment.Doctor?.DisplayName, appointment.Doctor?.Department?.Name),
                appointment.Status.GetDisplayName(),
                string.Join(Environment.NewLine, examination.Where(line => line.Length > 0)),
                string.Join(Environment.NewLine, (record?.Prescriptions ?? []).Select(prescription =>
                    $"{prescription.DisplayName}, {prescription.Frequency}, {prescription.DurationDays} gün")));
        }
    }
}
