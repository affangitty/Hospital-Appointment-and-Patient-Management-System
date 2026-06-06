using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.DTOs.Patient;

public class PatientResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public BloodGroup BloodGroup { get; set; }
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string? MedicalHistory { get; set; }
    public DateTime CreatedAt { get; set; }
}
