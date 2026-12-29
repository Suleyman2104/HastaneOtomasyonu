using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class DoctorConfiguration : PersonConfiguration<Doctor>
{
    protected override string TableName => "Doctors";

    protected override string IdentityNumberIndexName => IndexNames.DoctorIdentityNumber;

    protected override void ConfigurePerson(EntityTypeBuilder<Doctor> builder)
    {
        builder.Property(doctor => doctor.RoomNumber).HasMaxLength(EntityLimits.RoomNumberMax);

        // Departments (1) - (N) Doctors: doktoru olan bölüm silinemez.
        builder.HasOne(doctor => doctor.Department)
            .WithMany(department => department.Doctors)
            .HasForeignKey(doctor => doctor.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
