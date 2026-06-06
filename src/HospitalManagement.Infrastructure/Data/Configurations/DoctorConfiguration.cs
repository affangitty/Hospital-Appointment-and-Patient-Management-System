using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class DoctorConfiguration : IEntityTypeConfiguration<Doctor>
{
    public void Configure(EntityTypeBuilder<Doctor> builder)
    {
        builder.ToTable("Doctors");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.RegistrationNumber).HasMaxLength(50).IsRequired();
        builder.HasIndex(d => d.RegistrationNumber).IsUnique();
        builder.Property(d => d.Specialization).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Department).HasMaxLength(100).IsRequired();
        builder.Property(d => d.Qualification).HasMaxLength(200).IsRequired();
        builder.Property(d => d.ConsultationFee).HasPrecision(10, 2);
        builder.Property(d => d.AvailableDays).HasMaxLength(100).IsRequired();
    }
}
