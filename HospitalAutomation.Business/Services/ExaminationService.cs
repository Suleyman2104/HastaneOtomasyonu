using HospitalAutomation.Business.Abstract;
using HospitalAutomation.Business.Common;
using HospitalAutomation.Business.Exceptions;
using HospitalAutomation.Business.Models;
using HospitalAutomation.Business.Security;
using HospitalAutomation.DataAccess.Repositories.Abstract;
using HospitalAutomation.Entities;
using Microsoft.Extensions.Logging;

namespace HospitalAutomation.Business.Services;

public sealed class ExaminationService : SecuredService, IExaminationService
{
    private readonly IAppointmentRepository _appointments;
    private readonly TimeProvider _timeProvider;

    public ExaminationService(
        IAppointmentRepository appointments,
        TimeProvider timeProvider,
        IUserSession session,
        ILogger<ExaminationService> logger)
        : base(session, logger)
    {
        _appointments = appointments;
        _timeProvider = timeProvider;
    }

    public Task<OperationResult<MedicalRecord>> CompleteAsync(
        int appointmentId, ExaminationInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.Examine, async () =>
        {
            Appointment appointment = await FindAppointmentAsync(appointmentId, cancellationToken);
            if (appointment.AppointmentDate.Date > _timeProvider.GetLocalNow().Date)
            {
                throw new BusinessRuleException("Muayene, randevu gününden önce kaydedilemez.");
            }

            MedicalRecord record = appointment.CompleteExamination(
                input.Diagnosis, input.DoctorNotes, input.TreatmentPlan);
            record.PatientSummary = input.PatientSummary;
            SynchronizePrescriptions(record, input.Prescriptions);

            await _appointments.SaveChangesAsync(cancellationToken);
            return record;
        });

    public Task<OperationResult<MedicalRecord>> UpdateAsync(
        int appointmentId, ExaminationInput input, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.Examine, async () =>
        {
            Appointment appointment = await FindAppointmentAsync(appointmentId, cancellationToken);
            MedicalRecord record = appointment.MedicalRecord ?? throw new RecordNotFoundException("Muayene kaydı");

            record.Diagnosis = input.Diagnosis;
            record.DoctorNotes = input.DoctorNotes;
            record.TreatmentPlan = input.TreatmentPlan;
            record.PatientSummary = input.PatientSummary;
            SynchronizePrescriptions(record, input.Prescriptions);

            await _appointments.SaveChangesAsync(cancellationToken);
            return record;
        });

    public Task<OperationResult> DeleteAsync(int appointmentId, CancellationToken cancellationToken = default) =>
        ExecuteAsync(Permission.Examine, async () =>
        {
            Appointment appointment = await FindAppointmentAsync(appointmentId, cancellationToken);
            appointment.RemoveMedicalRecord();
            await _appointments.SaveChangesAsync(cancellationToken);
        });

    /// <summary>Reçeteyi ekrandaki listeyle eşitler: çıkarılanları siler, değişenleri günceller, yenileri ekler.</summary>
    private static void SynchronizePrescriptions(MedicalRecord record, IReadOnlyList<PrescriptionInput> lines)
    {
        Dictionary<int, Prescription> existing = record.Prescriptions.ToDictionary(prescription => prescription.Id);
        HashSet<int> keptIds = lines.Where(line => line.Id.HasValue).Select(line => line.Id!.Value).ToHashSet();

        foreach (Prescription removed in existing.Values.Where(prescription => !keptIds.Contains(prescription.Id)))
        {
            record.RemovePrescription(removed);
        }

        foreach (PrescriptionInput line in lines)
        {
            if (line.Id is not { } id)
            {
                record.AddPrescription(
                    line.MedicationName, line.Dosage, line.Frequency, line.DurationDays, line.Instructions);
                continue;
            }

            if (!existing.TryGetValue(id, out Prescription? prescription))
            {
                throw new RecordNotFoundException("Reçetedeki ilaç");
            }

            prescription.MedicationName = line.MedicationName;
            prescription.Dosage = line.Dosage;
            prescription.Frequency = line.Frequency;
            prescription.DurationDays = line.DurationDays;
            prescription.Instructions = line.Instructions;
        }
    }

    private async Task<Appointment> FindAppointmentAsync(int id, CancellationToken cancellationToken)
    {
        Appointment appointment = await _appointments.GetWithDetailsAsync(id, cancellationToken)
                                  ?? throw new RecordNotFoundException("Randevu");
        Session.EnsureOwnAppointment(appointment);
        return appointment;
    }
}
