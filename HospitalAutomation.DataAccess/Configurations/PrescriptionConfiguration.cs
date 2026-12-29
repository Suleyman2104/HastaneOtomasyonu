using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class PrescriptionConfiguration : BaseEntityConfiguration<Prescription>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions", table => table.HasCheckConstraint(
            "CK_Prescriptions_DurationDays",
            $"[DurationDays] BETWEEN {EntityLimits.PrescriptionDaysMin} AND {EntityLimits.PrescriptionDaysMax}"));

        builder.Property(prescription => prescription.MedicationName).HasMaxLength(EntityLimits.MedicationNameMax);
        builder.Property(prescription => prescription.Dosage).HasMaxLength(EntityLimits.DosageMax);
        builder.Property(prescription => prescription.Frequency).HasMaxLength(EntityLimits.FrequencyMax);
        builder.Property(prescription => prescription.Instructions).HasMaxLength(EntityLimits.InstructionsMax);
    }
}
