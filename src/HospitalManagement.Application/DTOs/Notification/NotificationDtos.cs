using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.DTOs.Notification;

public class NotificationResponseDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public Guid? AppointmentId { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class DeviceRegistrationDto
{
    public string Platform { get; set; } = string.Empty;
    public string DeviceToken { get; set; } = string.Empty;
}

public class UnreadCountDto
{
    public int Count { get; set; }
}
