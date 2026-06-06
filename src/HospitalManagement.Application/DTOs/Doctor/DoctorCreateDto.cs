namespace HospitalManagement.Application.DTOs.Doctor;

public class DoctorCreateDto
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public decimal ConsultationFee { get; set; }
    public string AvailableDays { get; set; } = string.Empty;
    public TimeOnly AvailableTimeFrom { get; set; }
    public TimeOnly AvailableTimeTo { get; set; }
}
