using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class PatientConfiguration : PersonConfiguration<Patient>
{
    protected override string TableName => "Patients";

    protected override string IdentityNumberIndexName => IndexNames.PatientIdentityNumber;

    protected override void ConfigurePerson(EntityTypeBuilder<Patient> builder)
    {
        builder.Property(patient => patient.BirthDate).HasColumnType("date");
        builder.Property(patient => patient.Address).HasMaxLength(EntityLimits.AddressMax);
    }
}
