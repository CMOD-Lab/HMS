using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Infrastructure.Data.Configurations;

/// <summary>EF Core configuration for Appointment entity.</summary>
public class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointment");
        builder.HasKey(a => a.AppointId);
        builder.Property(a => a.AppointId).HasColumnName("AppointID").ValueGeneratedOnAdd();
        builder.Property(a => a.DoctorId).HasColumnName("DoctorID");
        builder.Property(a => a.PatientId).HasColumnName("PatientID");
        builder.Property(a => a.Date).HasColumnType("datetime");
        builder.Property(a => a.AppointmentStatus).HasColumnName("Appointment_Status").HasConversion<int>();
        builder.Property(a => a.BillAmount).HasColumnName("Bill_Amount");
        builder.Property(a => a.BillStatus).HasColumnName("Bill_Status").HasConversion<string>().HasMaxLength(10);
        builder.Property(a => a.DoctorNotification).HasColumnName("DoctorNotification");
        builder.Property(a => a.PatientNotification).HasColumnName("PatientNotification");
        builder.Property(a => a.FeedbackStatus).HasColumnName("FeedbackStatus");
        builder.Property(a => a.Disease).HasMaxLength(100);
        builder.Property(a => a.Progress).HasMaxLength(100);
        builder.Property(a => a.Prescription).HasMaxLength(100);

        builder.HasOne(a => a.Doctor)
            .WithMany(d => d.Appointments)
            .HasForeignKey(a => a.DoctorId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(a => a.Patient)
            .WithMany(p => p.Appointments)
            .HasForeignKey(a => a.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
