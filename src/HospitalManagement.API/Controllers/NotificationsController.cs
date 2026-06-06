using HospitalManagement.Application.DTOs.Notification;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/notifications")]
[Authorize]
public class NotificationsController : BaseApiController
{
    private readonly INotificationService _notificationService;

    public NotificationsController(INotificationService notificationService)
    {
        _notificationService = notificationService;
    }

    /// <summary>Get paginated notifications for the current user.</summary>
    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var result = await _notificationService.GetUserNotificationsAsync(CurrentUserId, pagination, cancellationToken);
        return OkResponse(result);
    }

    /// <summary>Get unread notification count.</summary>
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount(CancellationToken cancellationToken)
    {
        var result = await _notificationService.GetUnreadCountAsync(CurrentUserId, cancellationToken);
        return OkResponse(result);
    }

    /// <summary>Mark a single notification as read.</summary>
    [HttpPatch("{id:guid}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id, CancellationToken cancellationToken)
    {
        await _notificationService.MarkAsReadAsync(id, CurrentUserId, cancellationToken);
        return OkResponse<object?>(null, "Notification marked as read");
    }

    /// <summary>Mark all notifications as read.</summary>
    [HttpPatch("read-all")]
    public async Task<IActionResult> MarkAllAsRead(CancellationToken cancellationToken)
    {
        await _notificationService.MarkAllAsReadAsync(CurrentUserId, cancellationToken);
        return OkResponse<object?>(null, "All notifications marked as read");
    }

    /// <summary>Register a device token for future push notifications (Azure NH ready).</summary>
    [HttpPost("register-device")]
    public async Task<IActionResult> RegisterDevice([FromBody] DeviceRegistrationDto dto, CancellationToken cancellationToken)
    {
        await _notificationService.RegisterDeviceAsync(CurrentUserId, dto, cancellationToken);
        return OkResponse<object?>(null, "Device registered successfully");
    }
}
