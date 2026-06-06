namespace HospitalManagement.Application.DTOs.Doctor;

public class DoctorUpdateDto
{
    public string? FullName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Specialization { get; set; }
    public string? Department { get; set; }
    public string? Qualification { get; set; }
    public int? ExperienceYears { get; set; }
    public decimal? ConsultationFee { get; set; }
    public string? AvailableDays { get; set; }
    public TimeOnly? AvailableTimeFrom { get; set; }
    public TimeOnly? AvailableTimeTo { get; set; }
}
