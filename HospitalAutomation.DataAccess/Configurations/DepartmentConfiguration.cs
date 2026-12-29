using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class DepartmentConfiguration : BaseEntityConfiguration<Department>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("Departments");

        builder.Property(department => department.Name).HasMaxLength(EntityLimits.DepartmentNameMax);
        builder.Property(department => department.Description).HasMaxLength(EntityLimits.DepartmentDescriptionMax);

        builder.HasIndex(department => department.Name).IsUnique().HasDatabaseName(IndexNames.DepartmentName);
    }
}
