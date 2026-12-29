using HospitalAutomation.Entities.Common;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

/// <summary>Doktor ve hasta tablolarında ortak olan kişisel bilgi sütunları.</summary>
internal abstract class PersonConfiguration<TPerson> : BaseEntityConfiguration<TPerson>
    where TPerson : Person
{
    protected abstract string TableName { get; }

    protected abstract string IdentityNumberIndexName { get; }

    protected sealed override void ConfigureEntity(EntityTypeBuilder<TPerson> builder)
    {
        builder.ToTable(TableName, table => table.HasCheckConstraint(
            $"CK_{TableName}_IdentityNumber",
            $"LEN([IdentityNumber]) = {EntityLimits.IdentityNumberLength} AND [IdentityNumber] NOT LIKE '%[^0-9]%'"));

        builder.Property(person => person.FirstName).HasMaxLength(EntityLimits.PersonNameMax);
        builder.Property(person => person.LastName).HasMaxLength(EntityLimits.PersonNameMax);
        builder.Property(person => person.IdentityNumber)
            .HasMaxLength(EntityLimits.IdentityNumberLength).IsFixedLength().IsUnicode(false);
        builder.Property(person => person.Phone).HasMaxLength(EntityLimits.PhoneLength).IsUnicode(false);
        builder.Property(person => person.Email).HasMaxLength(EntityLimits.EmailMax);

        builder.HasIndex(person => person.IdentityNumber).IsUnique().HasDatabaseName(IdentityNumberIndexName);
        builder.HasIndex(person => new { person.LastName, person.FirstName });

        ConfigurePerson(builder);
    }

    protected abstract void ConfigurePerson(EntityTypeBuilder<TPerson> builder);
}
