using HospitalManagement.Application.Interfaces;
using HospitalManagement.Application.Settings;
using Microsoft.Extensions.Options;

namespace HospitalManagement.API.BackgroundServices;

public class AppointmentReminderBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly NotificationSettings _settings;
    private readonly ILogger<AppointmentReminderBackgroundService> _logger;

    public AppointmentReminderBackgroundService(
        IServiceProvider serviceProvider,
        IOptions<NotificationSettings> settings,
        ILogger<AppointmentReminderBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _settings = settings.Value;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Appointment reminder background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SendRemindersAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending appointment reminders");
            }

            await Task.Delay(TimeSpan.FromMinutes(_settings.BackgroundServiceIntervalMinutes), stoppingToken);
        }
    }

    private async Task SendRemindersAsync(CancellationToken cancellationToken)
    {
        using var scope = _serviceProvider.CreateScope();
        var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

        var reminderDate = DateOnly.FromDateTime(DateTime.UtcNow.AddHours(_settings.ReminderHoursBefore));
        _logger.LogInformation("Checking appointment reminders for {Date}", reminderDate);

        await notificationService.SendRemindersForDateAsync(reminderDate, cancellationToken);
    }
}
