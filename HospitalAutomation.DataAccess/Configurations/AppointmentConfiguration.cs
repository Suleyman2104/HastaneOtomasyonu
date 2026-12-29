using HospitalAutomation.Entities;
using HospitalAutomation.Entities.Enums;
using HospitalAutomation.Entities.Validation;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalAutomation.DataAccess.Configurations;

internal sealed class AppointmentConfiguration : BaseEntityConfiguration<Appointment>
{
    protected override void ConfigureEntity(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments");

        builder.Property(appointment => appointment.AppointmentDate).HasPrecision(0);
        builder.Property(appointment => appointment.Complaint).HasMaxLength(EntityLimits.ComplaintMax);

        // Patients (1) - (N) Appointments ve Doctors (1) - (N) Appointments:
        // randevu geçmişi olan hasta veya doktor silinemez, yalnızca pasife alınır.
        builder.HasOne(appointment => appointment.Patient)
            .WithMany(patient => patient.Appointments)
            .HasForeignKey(appointment => appointment.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(appointment => appointment.Doctor)
            .WithMany(doctor => doctor.Appointments)
            .HasForeignKey(appointment => appointment.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);

        // Appointments (1) - (1) MedicalRecords: randevu silinirse muayene kaydı da silinir.
        builder.HasOne(appointment => appointment.MedicalRecord)
            .WithOne(record => record.Appointment)
            .HasForeignKey<MedicalRecord>(record => record.AppointmentId)
            .OnDelete(DeleteBehavior.Cascade);

        // Bir doktora aynı saat için ikinci randevu verilemez. İptal edilen ve hastanın
        // gelmediği randevular kapsam dışıdır, böylece boşalan saat yeniden kullanılabilir.
        builder.HasIndex(appointment => new { appointment.DoctorId, appointment.AppointmentDate })
            .IsUnique()
            .HasFilter($"[Status] IN ({(int)AppointmentStatus.Scheduled}, {(int)AppointmentStatus.Completed})")
            .HasDatabaseName(IndexNames.DoctorAppointmentSlot);

        builder.HasIndex(appointment => appointment.AppointmentDate);
    }
}
