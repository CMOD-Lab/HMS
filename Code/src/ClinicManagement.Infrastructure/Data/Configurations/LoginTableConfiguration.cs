using ClinicManagement.Domain.Entities;
using ClinicManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ClinicManagement.Infrastructure.Data.Configurations;

/// <summary>EF Core configuration for LoginTable entity.</summary>
public class LoginTableConfiguration : IEntityTypeConfiguration<LoginTable>
{
    public void Configure(EntityTypeBuilder<LoginTable> builder)
    {
        builder.ToTable("LoginTable");
        builder.HasKey(l => l.LoginId);
        builder.Property(l => l.LoginId).HasColumnName("LoginID").ValueGeneratedOnAdd();
        builder.Property(l => l.Password).HasMaxLength(20).IsRequired();
        builder.Property(l => l.Email).HasMaxLength(30).IsRequired();
        builder.HasIndex(l => l.Email).IsUnique();
        builder.Property(l => l.Type).HasConversion<int>().IsRequired();
    }
}
