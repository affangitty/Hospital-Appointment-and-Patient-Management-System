using AutoMapper;
using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;

namespace HospitalManagement.Application.Services;

public class AppointmentService : IAppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly INotificationService _notificationService;
    private readonly IMapper _mapper;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository,
        INotificationService notificationService,
        IMapper mapper)
    {
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _notificationService = notificationService;
        _mapper = mapper;
    }

    public async Task<PagedResult<AppointmentResponseDto>> GetAllAsync(
        PaginationParams pagination, DateOnly? date, AppointmentStatus? status, Guid? doctorId, CancellationToken cancellationToken = default)
    {
        var result = await _appointmentRepository.GetPagedWithFiltersAsync(pagination, date, status, doctorId, cancellationToken);
        return new PagedResult<AppointmentResponseDto>
        {
            Items = _mapper.Map<IEnumerable<AppointmentResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<AppointmentResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        await EnsureAccessAsync(appointment, currentUserId, currentUserRole, cancellationToken);
        return _mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetMyAppointmentsAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByUserIdAsync(userId, cancellationToken)
            ?? throw new NotFoundException("Patient profile not found for current user.");

        var appointments = await _appointmentRepository.GetByPatientIdAsync(patient.Id, cancellationToken);
        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments);
    }

    public async Task<IEnumerable<AppointmentResponseDto>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default)
    {
        if (!await _doctorRepository.ExistsAsync(doctorId, cancellationToken))
            throw new NotFoundException("Doctor", doctorId);

        var appointments = await _appointmentRepository.GetByDoctorIdAsync(doctorId, cancellationToken);
        return _mapper.Map<IEnumerable<AppointmentResponseDto>>(appointments);
    }

    public async Task<AppointmentResponseDto> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (!await _patientRepository.ExistsAsync(dto.PatientId, cancellationToken))
            throw new NotFoundException("Patient", dto.PatientId);

        var doctor = await _doctorRepository.GetByIdAsync(dto.DoctorId, cancellationToken)
            ?? throw new NotFoundException("Doctor", dto.DoctorId);

        if (await _appointmentRepository.HasConflictAsync(dto.DoctorId, dto.AppointmentDate, dto.AppointmentTime, cancellationToken: cancellationToken))
            throw new BusinessException("Doctor is not available at the selected date and time.");

        var dayName = dto.AppointmentDate.ToString("ddd");
        var availableDays = doctor.AvailableDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!availableDays.Any(d => d.Equals(dayName, StringComparison.OrdinalIgnoreCase)))
            throw new BusinessException("Doctor is not available on the selected day.");

        if (dto.AppointmentTime < doctor.AvailableTimeFrom || dto.AppointmentTime > doctor.AvailableTimeTo)
            throw new BusinessException("Appointment time is outside doctor's available hours.");

        var count = await _appointmentRepository.GetCountAsync(cancellationToken);
        var appointment = new Appointment
        {
            AppointmentNumber = $"APT-{(count + 1):D5}",
            PatientId = dto.PatientId,
            DoctorId = dto.DoctorId,
            AppointmentDate = dto.AppointmentDate,
            AppointmentTime = dto.AppointmentTime,
            Status = AppointmentStatus.Scheduled,
            ReasonForVisit = dto.ReasonForVisit,
            Notes = dto.Notes
        };

        await _appointmentRepository.AddAsync(appointment, cancellationToken);
        var created = await _appointmentRepository.GetByIdWithDetailsAsync(appointment.Id, cancellationToken);
        if (created is not null)
            await _notificationService.NotifyAppointmentEventAsync(created, NotificationType.AppointmentBooked, cancellationToken);

        return _mapper.Map<AppointmentResponseDto>(created);
    }

    public async Task<AppointmentResponseDto> UpdateAsync(Guid id, AppointmentUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        if (appointment.Status == AppointmentStatus.Cancelled || appointment.Status == AppointmentStatus.Completed)
            throw new BusinessException("Cannot update a cancelled or completed appointment.");

        var newDate = dto.AppointmentDate ?? appointment.AppointmentDate;
        var newTime = dto.AppointmentTime ?? appointment.AppointmentTime;

        if (dto.AppointmentDate.HasValue || dto.AppointmentTime.HasValue)
        {
            if (await _appointmentRepository.HasConflictAsync(appointment.DoctorId, newDate, newTime, id, cancellationToken))
                throw new BusinessException("Doctor is not available at the selected date and time.");
        }

        var wasRescheduled = dto.AppointmentDate.HasValue || dto.AppointmentTime.HasValue;

        if (dto.AppointmentDate.HasValue) appointment.AppointmentDate = dto.AppointmentDate.Value;
        if (dto.AppointmentTime.HasValue) appointment.AppointmentTime = dto.AppointmentTime.Value;
        if (!string.IsNullOrWhiteSpace(dto.ReasonForVisit)) appointment.ReasonForVisit = dto.ReasonForVisit;
        if (dto.Notes is not null) appointment.Notes = dto.Notes;

        await _appointmentRepository.UpdateAsync(appointment, cancellationToken);

        if (wasRescheduled)
            await _notificationService.NotifyAppointmentEventAsync(appointment, NotificationType.AppointmentRescheduled, cancellationToken);

        return _mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task<AppointmentResponseDto> UpdateStatusAsync(Guid id, AppointmentStatusUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        appointment.Status = dto.Status;
        if (dto.Status == AppointmentStatus.Cancelled)
            appointment.CancelledReason = dto.CancelledReason;

        await _appointmentRepository.UpdateAsync(appointment, cancellationToken);

        var notificationType = dto.Status switch
        {
            AppointmentStatus.Confirmed => NotificationType.AppointmentConfirmed,
            AppointmentStatus.Cancelled => NotificationType.AppointmentCancelled,
            AppointmentStatus.Completed => NotificationType.AppointmentCompleted,
            _ => (NotificationType?)null
        };

        if (notificationType.HasValue)
            await _notificationService.NotifyAppointmentEventAsync(appointment, notificationType.Value, cancellationToken);

        return _mapper.Map<AppointmentResponseDto>(appointment);
    }

    public async Task CancelAsync(Guid id, string? reason, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdAsync(id, cancellationToken)
            ?? throw new NotFoundException("Appointment", id);

        appointment.Status = AppointmentStatus.Cancelled;
        appointment.CancelledReason = reason;
        await _appointmentRepository.UpdateAsync(appointment, cancellationToken);

        var fullAppointment = await _appointmentRepository.GetByIdWithDetailsAsync(id, cancellationToken);
        if (fullAppointment is not null)
            await _notificationService.NotifyAppointmentEventAsync(fullAppointment, NotificationType.AppointmentCancelled, cancellationToken);
    }

    private async Task EnsureAccessAsync(Appointment appointment, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken)
    {
        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != appointment.PatientId)
                throw new UnauthorizedAccessException("You can only view your own appointments.");
        }
        else if (currentUserRole == UserRole.Doctor.ToString())
        {
            var doctor = await _doctorRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (doctor?.Id != appointment.DoctorId)
                throw new UnauthorizedAccessException("You can only view your own appointments.");
        }
    }
}
