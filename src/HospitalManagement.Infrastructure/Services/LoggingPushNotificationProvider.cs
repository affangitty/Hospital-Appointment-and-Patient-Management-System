using HospitalManagement.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace HospitalManagement.Infrastructure.Services;

/// <summary>
/// Stub push provider that logs messages.
/// </summary>
public class LoggingPushNotificationProvider : IPushNotificationProvider
{
    private readonly ILogger<LoggingPushNotificationProvider> _logger;

    public LoggingPushNotificationProvider(ILogger<LoggingPushNotificationProvider> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(Guid userId, string title, string message, CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "[PUSH STUB] Would send push to User {UserId} | Title: {Title} | Message: {Message}",
            userId, title, message);

        return Task.CompletedTask;
    }
}
