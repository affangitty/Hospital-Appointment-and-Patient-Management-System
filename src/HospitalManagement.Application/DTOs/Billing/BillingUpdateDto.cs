namespace HospitalManagement.Application.DTOs.Billing;

public class BillingUpdateDto
{
    public decimal? ConsultationFee { get; set; }
    public decimal? MedicineFee { get; set; }
    public decimal? LabFee { get; set; }
    public decimal? OtherCharges { get; set; }
    public decimal? Discount { get; set; }
}
