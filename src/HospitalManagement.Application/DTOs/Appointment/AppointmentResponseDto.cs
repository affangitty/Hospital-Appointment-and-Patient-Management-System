using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.DTOs.Appointment;

public class AppointmentResponseDto
{
    public Guid Id { get; set; }
    public string AppointmentNumber { get; set; } = string.Empty;
    public Guid PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientCode { get; set; } = string.Empty;
    public Guid DoctorId { get; set; }
    public string DoctorName { get; set; } = string.Empty;
    public string DoctorSpecialization { get; set; } = string.Empty;
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public AppointmentStatus Status { get; set; }
    public string ReasonForVisit { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public string? CancelledReason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class AppointmentStatusUpdateDto
{
    public AppointmentStatus Status { get; set; }
    public string? CancelledReason { get; set; }
}
