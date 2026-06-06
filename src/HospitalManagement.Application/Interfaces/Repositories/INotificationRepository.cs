using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface INotificationRepository : IGenericRepository<Notification>
{
    Task<PagedResult<Notification>> GetByUserIdAsync(Guid userId, PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<bool> ExistsForAppointmentAsync(Guid appointmentId, NotificationType type, CancellationToken cancellationToken = default);
    Task MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default);
    Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default);
}

public interface IDeviceRegistrationRepository
{
    Task<DeviceRegistration?> GetByUserAndTokenAsync(Guid userId, string deviceToken, CancellationToken cancellationToken = default);
    Task<IEnumerable<DeviceRegistration>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<DeviceRegistration> AddAsync(DeviceRegistration registration, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
