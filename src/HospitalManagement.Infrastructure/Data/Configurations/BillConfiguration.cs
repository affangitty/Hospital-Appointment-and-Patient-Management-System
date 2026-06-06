using HospitalManagement.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HospitalManagement.Infrastructure.Data.Configurations;

public class BillConfiguration : IEntityTypeConfiguration<Bill>
{
    public void Configure(EntityTypeBuilder<Bill> builder)
    {
        builder.ToTable("Bills");
        builder.HasKey(b => b.Id);
        builder.Property(b => b.BillNumber).HasMaxLength(20).IsRequired();
        builder.HasIndex(b => b.BillNumber).IsUnique();
        builder.HasIndex(b => b.AppointmentId).IsUnique();
        builder.Property(b => b.ConsultationFee).HasPrecision(10, 2);
        builder.Property(b => b.MedicineFee).HasPrecision(10, 2);
        builder.Property(b => b.LabFee).HasPrecision(10, 2);
        builder.Property(b => b.OtherCharges).HasPrecision(10, 2);
        builder.Property(b => b.Discount).HasPrecision(10, 2);
        builder.Property(b => b.PaidAmount).HasPrecision(10, 2);
        builder.Property(b => b.Status).HasConversion<int>();
        builder.Property(b => b.PaymentMethod).HasMaxLength(50);
        builder.Ignore(b => b.TotalAmount);

        builder.HasOne(b => b.Appointment)
            .WithOne(a => a.Bill)
            .HasForeignKey<Bill>(b => b.AppointmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(b => b.Patient)
            .WithMany(p => p.Bills)
            .HasForeignKey(b => b.PatientId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
