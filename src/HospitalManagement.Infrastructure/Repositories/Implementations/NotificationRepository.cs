using HospitalManagement.Application.Interfaces.Repositories;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class NotificationRepository : GenericRepository<Notification>, INotificationRepository
{
    public NotificationRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<PagedResult<Notification>> GetByUserIdAsync(Guid userId, PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(n => n.UserId == userId);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Notification>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<int> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(n => n.UserId == userId && !n.IsRead, cancellationToken);

    public async Task<bool> ExistsForAppointmentAsync(Guid appointmentId, NotificationType type, CancellationToken cancellationToken = default) =>
        await _dbSet.AnyAsync(n => n.AppointmentId == appointmentId && n.Type == type, cancellationToken);

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var notification = await _dbSet.FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId, cancellationToken);
        if (notification is not null)
        {
            notification.IsRead = true;
            notification.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        await _dbSet
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s
                .SetProperty(n => n.IsRead, true)
                .SetProperty(n => n.UpdatedAt, DateTime.UtcNow), cancellationToken);
    }
}

public class DeviceRegistrationRepository : IDeviceRegistrationRepository
{
    private readonly ApplicationDbContext _context;

    public DeviceRegistrationRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DeviceRegistration?> GetByUserAndTokenAsync(Guid userId, string deviceToken, CancellationToken cancellationToken = default) =>
        await _context.DeviceRegistrations.FirstOrDefaultAsync(d => d.UserId == userId && d.DeviceToken == deviceToken, cancellationToken);

    public async Task<IEnumerable<DeviceRegistration>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _context.DeviceRegistrations.Where(d => d.UserId == userId).ToListAsync(cancellationToken);

    public async Task<DeviceRegistration> AddAsync(DeviceRegistration registration, CancellationToken cancellationToken = default)
    {
        await _context.DeviceRegistrations.AddAsync(registration, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return registration;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var registration = await _context.DeviceRegistrations.FindAsync([id], cancellationToken);
        if (registration is not null)
        {
            registration.IsDeleted = true;
            registration.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync(cancellationToken);
        }
    }
}
