namespace HospitalManagement.Application.DTOs.LabReport;

public class LabReportUpdateDto
{
    public string? TestName { get; set; }
    public DateOnly? TestDate { get; set; }
    public string? Result { get; set; }
    public string? Remarks { get; set; }
}
