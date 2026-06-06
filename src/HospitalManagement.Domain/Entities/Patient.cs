using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Domain.Entities;

public class Patient : BaseEntity
{
    public Guid UserId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public BloodGroup BloodGroup { get; set; }
    public string Address { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string? MedicalHistory { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<LabReport> LabReports { get; set; } = new List<LabReport>();
    public ICollection<Bill> Bills { get; set; } = new List<Bill>();
}
