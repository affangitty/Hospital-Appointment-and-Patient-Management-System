using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Domain.Entities;

public class Bill : BaseEntity
{
    public string BillNumber { get; set; } = string.Empty;
    public Guid AppointmentId { get; set; }
    public Guid PatientId { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal MedicineFee { get; set; }
    public decimal LabFee { get; set; }
    public decimal OtherCharges { get; set; }
    public decimal Discount { get; set; }
    public decimal PaidAmount { get; set; }
    public BillingStatus Status { get; set; } = BillingStatus.Pending;
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }

    public decimal TotalAmount => ConsultationFee + MedicineFee + LabFee + OtherCharges - Discount;

    public Appointment Appointment { get; set; } = null!;
    public Patient Patient { get; set; } = null!;
}
