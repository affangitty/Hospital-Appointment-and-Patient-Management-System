using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.DTOs.Billing;

public class BillingResponseDto
{
    public Guid Id { get; set; }
    public string BillNumber { get; set; } = string.Empty;
    public Guid AppointmentId { get; set; }
    public string AppointmentNumber { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public decimal ConsultationFee { get; set; }
    public decimal MedicineFee { get; set; }
    public decimal LabFee { get; set; }
    public decimal OtherCharges { get; set; }
    public decimal Discount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public BillingStatus Status { get; set; }
    public DateTime? PaymentDate { get; set; }
    public string? PaymentMethod { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class PaymentRecordDto
{
    public decimal PaidAmount { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
}

public class BillingSummaryDto
{
    public decimal TotalRevenue { get; set; }
    public decimal PendingAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public int TotalBills { get; set; }
    public int PendingBills { get; set; }
    public int PaidBills { get; set; }
}
