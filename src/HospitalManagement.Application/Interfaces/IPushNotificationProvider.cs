namespace HospitalManagement.Application.Interfaces;

public interface IPushNotificationProvider
{
    Task SendAsync(Guid userId, string title, string message, CancellationToken cancellationToken = default);
}
