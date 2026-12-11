using ClinicManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Infrastructure.Data.Configurations;

/// <summary>EF Core configuration for Doctor entity.</summary>
public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctor");
        builder.HasKey(d => d.DoctorId);
        builder.Property(d => d.DoctorId).HasColumnName("DoctorID").ValueGeneratedNever();
        builder.Property(d => d.Name).HasMaxLength(30).IsRequired();
        builder.Property(d => d.Phone).HasMaxLength(11);
        builder.Property(d => d.Address).HasMaxLength(40);
        builder.Property(d => d.BirthDate).HasColumnType("date").IsRequired();
        builder.Property(d => d.Gender).HasColumnType("char(1)").IsRequired();
        builder.Property(d => d.ChargesPerVisit).HasColumnName("Charges_Per_Visit").IsRequired();
        builder.Property(d => d.MonthlySalary).HasColumnName("MonthlySalary");
        builder.Property(d => d.ReputeIndex).HasColumnName("ReputeIndex");
        builder.Property(d => d.PatientsTreated).HasColumnName("Patients_Treated").HasDefaultValue(0).IsRequired();
        builder.Property(d => d.Qualification).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Specialization).HasMaxLength(100);
        builder.Property(d => d.WorkExperience).HasColumnName("Work_Experience");
        builder.Property(d => d.Status).IsRequired();

        builder.HasOne(d => d.Department)
            .WithMany(dep => dep.Doctors)
            .HasForeignKey(d => d.DeptNo);

        builder.HasOne(d => d.Login)
            .WithOne(l => l.Doctor)
            .HasForeignKey<Doctor>(d => d.DoctorId);
    }
}
