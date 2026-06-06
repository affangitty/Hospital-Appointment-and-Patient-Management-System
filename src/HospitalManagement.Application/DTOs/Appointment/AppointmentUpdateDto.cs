namespace HospitalManagement.Application.DTOs.Appointment;

public class AppointmentUpdateDto
{
    public DateOnly? AppointmentDate { get; set; }
    public TimeOnly? AppointmentTime { get; set; }
    public string? ReasonForVisit { get; set; }
    public string? Notes { get; set; }
}
