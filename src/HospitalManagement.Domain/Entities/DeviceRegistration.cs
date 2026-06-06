namespace HospitalManagement.Domain.Entities;

public class DeviceRegistration : BaseEntity
{
    public Guid UserId { get; set; }
    public string Platform { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
