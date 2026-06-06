namespace HospitalManagement.Domain.Entities;

public class Doctor : BaseEntity
{
    public Guid UserId { get; set; }
    public string RegistrationNumber { get; set; } = string.Empty;
    public string Specialization { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Qualification { get; set; } = string.Empty;
    public int ExperienceYears { get; set; }
    public decimal ConsultationFee { get; set; }
    public string AvailableDays { get; set; } = string.Empty;
    public TimeOnly AvailableTimeFrom { get; set; }
    public TimeOnly AvailableTimeTo { get; set; }

    public User User { get; set; } = null!;
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
    public ICollection<Prescription> Prescriptions { get; set; } = new List<Prescription>();
    public ICollection<LabReport> LabReports { get; set; } = new List<LabReport>();
}
