namespace HospitalManagement.Domain.Entities;

public class LabReport : BaseEntity
{
    public Guid PatientId { get; set; }
    public Guid? AppointmentId { get; set; }
    public Guid DoctorId { get; set; }
    public string TestName { get; set; } = string.Empty;
    public DateOnly TestDate { get; set; }
    public string? Result { get; set; }
    public string? FilePath { get; set; }
    public string? FileOriginalName { get; set; }
    public long? FileSizeBytes { get; set; }
    public string? Remarks { get; set; }

    public Patient Patient { get; set; } = null!;
    public Appointment? Appointment { get; set; }
    public Doctor Doctor { get; set; } = null!;
}
