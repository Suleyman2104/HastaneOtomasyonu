using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class MedicalRecordConfiguration : BaseEntityConfiguration<MedicalRecord>
{
    protected override void ConfigureEntity(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("MedicalRecords");

        builder.Property(record => record.Diagnosis).HasMaxLength(EntityLimits.DiagnosisMax);
        builder.Property(record => record.DoctorNotes).HasMaxLength(EntityLimits.DoctorNotesMax);
        builder.Property(record => record.TreatmentPlan).HasMaxLength(EntityLimits.TreatmentPlanMax);
        builder.Property(record => record.PatientSummary).HasMaxLength(EntityLimits.PatientSummaryMax);

        // MedicalRecords (1) - (N) Prescriptions: muayene kaydı silinirse reçetesi de silinir.
        builder.HasMany(record => record.Prescriptions)
            .WithOne(prescription => prescription.MedicalRecord)
            .HasForeignKey(prescription => prescription.MedicalRecordId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
