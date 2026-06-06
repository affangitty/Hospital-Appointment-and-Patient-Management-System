namespace HospitalManagement.Application.DTOs.Billing;

public class BillingCreateDto
{
    public Guid AppointmentId { get; set; }
    public decimal ConsultationFee { get; set; }
    public decimal MedicineFee { get; set; }
    public decimal LabFee { get; set; }
    public decimal OtherCharges { get; set; }
    public decimal Discount { get; set; }
}
