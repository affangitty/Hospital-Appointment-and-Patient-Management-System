using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Domain.Entities;

public class Notification : BaseEntity
{
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public Guid? AppointmentId { get; set; }
    public bool IsRead { get; set; }
    public bool IsPushSent { get; set; }

    public User User { get; set; } = null!;
    public Appointment? Appointment { get; set; }
}
