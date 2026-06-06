namespace HospitalManagement.Application.DTOs.Prescription;

public class PrescriptionUpdateDto
{
    public string? Diagnosis { get; set; }
    public string? Notes { get; set; }
    public DateOnly? FollowUpDate { get; set; }
    public List<PrescriptionItemDto>? Items { get; set; }
}
