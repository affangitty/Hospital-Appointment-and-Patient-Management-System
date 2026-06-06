using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.PatientCode).HasMaxLength(20).IsRequired();
        builder.HasIndex(p => p.PatientCode).IsUnique();
        builder.Property(p => p.Gender).HasConversion<int>();
        builder.Property(p => p.BloodGroup).HasConversion<int>();
        builder.Property(p => p.Address).HasMaxLength(300).IsRequired();
        builder.Property(p => p.EmergencyContactName).HasMaxLength(100).IsRequired();
        builder.Property(p => p.EmergencyContactPhone).HasMaxLength(15).IsRequired();
        builder.Property(p => p.MedicalHistory).HasMaxLength(2000);
    }
}
