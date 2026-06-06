using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class LabReportConfiguration : IEntityTypeConfiguration<LabReport>
{
    public void Configure(EntityTypeBuilder<LabReport> builder)
    {
        builder.ToTable("LabReports");
        builder.HasKey(l => l.Id);
        builder.Property(l => l.TestName).HasMaxLength(200).IsRequired();
        builder.Property(l => l.Result).HasMaxLength(5000);
        builder.Property(l => l.FilePath).HasMaxLength(500);
        builder.Property(l => l.FileOriginalName).HasMaxLength(255);
        builder.Property(l => l.Remarks).HasMaxLength(1000);

        builder.HasOne(l => l.Patient)
            .WithMany(p => p.LabReports)
            .HasForeignKey(l => l.PatientId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(l => l.Appointment)
            .WithMany()
            .HasForeignKey(l => l.AppointmentId)
            .OnDelete(DeleteBehavior.SetNull);

        builder.HasOne(l => l.Doctor)
            .WithMany(d => d.LabReports)
            .HasForeignKey(l => l.DoctorId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
