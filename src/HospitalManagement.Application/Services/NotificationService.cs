using AutoMapper;
using HospitalManagement.Application.DTOs.Notification;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Application.Interfaces.Repositories;
using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;

namespace HospitalManagement.Application.Services;

public class NotificationService : INotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly IDeviceRegistrationRepository _deviceRegistrationRepository;
    private readonly IPushNotificationProvider _pushProvider;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IMapper _mapper;

    public NotificationService(
        INotificationRepository notificationRepository,
        IDeviceRegistrationRepository deviceRegistrationRepository,
        IPushNotificationProvider pushProvider,
        IAppointmentRepository appointmentRepository,
        IMapper mapper)
    {
        _notificationRepository = notificationRepository;
        _deviceRegistrationRepository = deviceRegistrationRepository;
        _pushProvider = pushProvider;
        _appointmentRepository = appointmentRepository;
        _mapper = mapper;
    }

    public async Task NotifyAppointmentEventAsync(Appointment appointment, NotificationType type, CancellationToken cancellationToken = default)
    {
        var fullAppointment = appointment.Patient?.User is not null
            ? appointment
            : await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, cancellationToken)
              ?? appointment;

        var (title, message) = BuildMessage(fullAppointment, type);

        var patientUserId = fullAppointment.Patient.UserId;
        await CreateAndPushAsync(patientUserId, title, message, type, fullAppointment.Id, cancellationToken);

        var doctorUserId = fullAppointment.Doctor.UserId;
        if (type is NotificationType.AppointmentBooked or NotificationType.AppointmentCancelled or NotificationType.AppointmentRescheduled)
        {
            await CreateAndPushAsync(doctorUserId, title, message, type, fullAppointment.Id, cancellationToken);
        }
    }

    public async Task SendRemindersForDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var appointments = await _appointmentRepository.GetAppointmentsForReminderAsync(date, cancellationToken);

        foreach (var appointment in appointments)
        {
            if (await _notificationRepository.ExistsForAppointmentAsync(appointment.Id, NotificationType.AppointmentReminder, cancellationToken))
                continue;

            await NotifyAppointmentEventAsync(appointment, NotificationType.AppointmentReminder, cancellationToken);
        }
    }

    public async Task<PagedResult<NotificationResponseDto>> GetUserNotificationsAsync(Guid userId, PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var result = await _notificationRepository.GetByUserIdAsync(userId, pagination, cancellationToken);
        return new PagedResult<NotificationResponseDto>
        {
            Items = _mapper.Map<IEnumerable<NotificationResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<UnreadCountDto> GetUnreadCountAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var count = await _notificationRepository.GetUnreadCountAsync(userId, cancellationToken);
        return new UnreadCountDto { Count = count };
    }

    public async Task MarkAsReadAsync(Guid notificationId, Guid userId, CancellationToken cancellationToken = default)
    {
        var notification = await _notificationRepository.GetByIdAsync(notificationId, cancellationToken);
        if (notification is null || notification.UserId != userId)
            throw new NotFoundException("Notification", notificationId);

        await _notificationRepository.MarkAsReadAsync(notificationId, userId, cancellationToken);
    }

    public async Task MarkAllAsReadAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _notificationRepository.MarkAllAsReadAsync(userId, cancellationToken);

    public async Task RegisterDeviceAsync(Guid userId, DeviceRegistrationDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _deviceRegistrationRepository.GetByUserAndTokenAsync(userId, dto.DeviceToken, cancellationToken);
        if (existing is not null)
            return;

        await _deviceRegistrationRepository.AddAsync(new DeviceRegistration
        {
            UserId = userId,
            Platform = dto.Platform,
            DeviceToken = dto.DeviceToken
        }, cancellationToken);
    }

    private async Task CreateAndPushAsync(
        Guid userId, string title, string message, NotificationType type, Guid appointmentId, CancellationToken cancellationToken)
    {
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            AppointmentId = appointmentId
        };

        await _notificationRepository.AddAsync(notification, cancellationToken);

        try
        {
            await _pushProvider.SendAsync(userId, title, message, cancellationToken);
            notification.IsPushSent = true;
            await _notificationRepository.UpdateAsync(notification, cancellationToken);
        }
        catch
        {
            // Push failure should not block the main flow; notification is still stored in DB
        }
    }

    private static (string Title, string Message) BuildMessage(Appointment appointment, NotificationType type)
    {
        var aptInfo = $"{appointment.AppointmentNumber} on {appointment.AppointmentDate:yyyy-MM-dd} at {appointment.AppointmentTime:HH:mm}";
        var doctorName = appointment.Doctor?.User?.FullName ?? "your doctor";
        var patientName = appointment.Patient?.User?.FullName ?? "patient";

        return type switch
        {
            NotificationType.AppointmentBooked => (
                "Appointment Scheduled",
                $"Your appointment {aptInfo} with Dr. {doctorName} has been scheduled."),
            NotificationType.AppointmentConfirmed => (
                "Appointment Confirmed",
                $"Your appointment {aptInfo} with Dr. {doctorName} has been confirmed."),
            NotificationType.AppointmentCancelled => (
                "Appointment Cancelled",
                $"Appointment {aptInfo} has been cancelled.{(appointment.CancelledReason is not null ? $" Reason: {appointment.CancelledReason}" : "")}"),
            NotificationType.AppointmentCompleted => (
                "Appointment Completed",
                $"Your appointment {aptInfo} with Dr. {doctorName} has been marked as completed."),
            NotificationType.AppointmentReminder => (
                "Appointment Reminder",
                $"Reminder: You have an appointment {aptInfo} with Dr. {doctorName} tomorrow."),
            NotificationType.AppointmentRescheduled => (
                "Appointment Rescheduled",
                $"Your appointment has been rescheduled to {appointment.AppointmentDate:yyyy-MM-dd} at {appointment.AppointmentTime:HH:mm} with Dr. {doctorName}."),
            _ => ("Notification", $"Update for appointment {aptInfo}.")
        };
    }
}
