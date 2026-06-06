using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Notification;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces;

public interface INotificationService
{
    Task NotifyAppointmentEventAsync(Appointment appointment, NotificationType type, CancellationToken cancellationToken = default);
    Task SendRemindersForDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<PagedResult<NotificationResponseDto>> GetUserNotificationsAsync(Guid userId, PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<UnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
    Task RegisterDeviceAsync(Guid userId, DeviceRegistrationDto dto, CancellationToken cancellationToken = default);
}
