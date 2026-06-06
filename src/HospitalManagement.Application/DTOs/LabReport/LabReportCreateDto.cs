namespace HospitalManagement.Application.DTOs.LabReport;

public class LabReportCreateDto
{
    public Guid PatientId { get; set; }
    public Guid? AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public DateOnly TestDate { get; set; }
    public string? Result { get; set; }
    public string? Remarks { get; set; }
}
