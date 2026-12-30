using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class UserConfiguration : BaseEntityConfiguration<User>
{
    protected override void ConfigureEntity(EntityTypeBuilder<User> builder)
    {
        // Doktor hesabı bir doktora bağlıdır, diğer hesaplar değildir.
        builder.ToTable("Users", table => table.HasCheckConstraint(
            "CK_Users_DoctorId",
            $"([Role] = {(int)UserRole.Doctor} AND [DoctorId] IS NOT NULL) OR ([Role] <> {(int)UserRole.Doctor} AND [DoctorId] IS NULL)"));

        builder.Property(user => user.Username).HasMaxLength(EntityLimits.UsernameMax).IsUnicode(false);
        builder.Property(user => user.FullName).HasMaxLength(EntityLimits.UserFullNameMax);
        builder.Property(user => user.PasswordHash).HasMaxLength(EntityLimits.PasswordHashMax).IsUnicode(false);
        builder.Property(user => user.LastLoginAt).HasPrecision(0);

        builder.HasIndex(user => user.Username).IsUnique().HasDatabaseName(IndexNames.Username);

        // Doctors (1) - (0..1) Users: bir doktorun en fazla bir hesabı olur; hesabı olan doktor silinemez.
        builder.HasOne(user => user.Doctor)
            .WithOne()
            .HasForeignKey<User>(user => user.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(user => user.DoctorId).IsUnique().HasDatabaseName(IndexNames.UserDoctor);
    }
}
