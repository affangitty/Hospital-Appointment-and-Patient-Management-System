namespace HospitalManagement.Application.DTOs.LabReport;

public class LabReportResponseDto
{
    public Guid Id { get; set; }
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public Guid? AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string TestName { get; set; } = string.Empty;
    public DateOnly TestDate { get; set; }
    public string? Result { get; set; }
    public string? FilePath { get; set; }
    public string? FileOriginalName { get; set; }
    public long? FileSizeBytes { get; set; }
    public string? Remarks { get; set; }
    public DateTime CreatedAt { get; set; }
}
