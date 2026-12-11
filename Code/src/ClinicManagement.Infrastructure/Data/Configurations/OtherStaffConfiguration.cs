using ClinicManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Infrastructure.Data.Configurations;

/// <summary>EF Core configuration for OtherStaff entity.</summary>
public class OtherStaffConfiguration : IEntityTypeConfiguration<OtherStaff>
{
    public void Configure(EntityTypeBuilder<OtherStaff> builder)
    {
        builder.ToTable("OtherStaff");
        builder.HasKey(s => s.StaffId);
        builder.Property(s => s.StaffId).HasColumnName("StaffID").ValueGeneratedOnAdd();
        builder.Property(s => s.Name).HasMaxLength(30).IsRequired();
        builder.Property(s => s.Phone).HasMaxLength(11);
        builder.Property(s => s.Address).HasMaxLength(30);
        builder.Property(s => s.Designation).HasMaxLength(15).IsRequired();
        builder.Property(s => s.Gender).HasColumnType("char(1)").IsRequired();
        builder.Property(s => s.BirthDate).HasColumnType("date");
        builder.Property(s => s.HighestQualification).HasMaxLength(50);
        builder.Property(s => s.Salary);
    }
}
