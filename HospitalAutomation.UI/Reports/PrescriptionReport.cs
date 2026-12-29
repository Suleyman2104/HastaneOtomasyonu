using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using HospitalAutomation.Entities;

namespace HospitalAutomation.UI.Reports;

/// <summary>Hastaya verilen reçete çıktısı.</summary>
public sealed class PrescriptionReport : HospitalReport
{
    /// <param name="appointment">Hasta, doktor, muayene ve reçeteyle birlikte yüklenmiş randevu.</param>
    public PrescriptionReport(Appointment appointment) : base("Reçete")
    {
        AddInfo(
            ("Hasta", appointment.Patient?.FullName),
            ("T.C. kimlik no", appointment.Patient?.IdentityNumber),
            ("Yaş", appointment.Patient?.Age.ToString()),
            ("Doktor", appointment.Doctor?.DisplayName),
            ("Bölüm", appointment.Doctor?.Department?.Name),
            ("Muayene tarihi", $"{appointment.AppointmentDate:dd.MM.yyyy HH:mm}"),
            ("Tanı", appointment.MedicalRecord?.Diagnosis));

        var rows = (appointment.MedicalRecord?.Prescriptions ?? [])
            .Select(prescription => new PrescriptionRow(
                prescription.MedicationName, prescription.Dosage, prescription.Frequency,
                $"{prescription.DurationDays} gün", prescription.Instructions ?? string.Empty))
            .ToList();

        AddTable("İlaçlar", rows,
            new ReportColumn("İlaç", nameof(PrescriptionRow.Medication), 2.2),
            new ReportColumn("Doz", nameof(PrescriptionRow.Dosage), 1),
            new ReportColumn("Kullanım", nameof(PrescriptionRow.Frequency), 1.8),
            new ReportColumn("Süre", nameof(PrescriptionRow.Duration), 0.8),
            new ReportColumn("Açıklama", nameof(PrescriptionRow.Instructions), 2.4));

        var signature = new ReportFooterBand { HeightF = 110F };
        signature.Controls.Add(new XRLabel
        {
            Multiline = true,
            Text = $"{appointment.Doctor?.DisplayName}{Environment.NewLine}Kaşe / İmza",
            BoundsF = new RectangleF(ContentWidth - 250F, 50F, 250F, 44F),
            TextAlignment = TextAlignment.TopCenter
        });
        Bands.Add(signature);
    }

    public sealed record PrescriptionRow(
        string Medication, string Dosage, string Frequency, string Duration, string Instructions);
}
