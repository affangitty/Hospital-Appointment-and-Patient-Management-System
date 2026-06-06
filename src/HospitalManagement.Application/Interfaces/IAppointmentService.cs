using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces;

public interface IAppointmentService
{
    Task<PagedResult<AppointmentResponseDto>> GetAllAsync(PaginationParams pagination, DateOnly? date, AppointmentStatus? status, Guid? doctorId, CancellationToken cancellationToken = default);
    Task<AppointmentResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentResponseDto>> GetMyAppointmentsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AppointmentResponseDto>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<AppointmentResponseDto> CreateAsync(AppointmentCreateDto dto, CancellationToken cancellationToken = default);
    Task<AppointmentResponseDto> UpdateAsync(Guid id, AppointmentUpdateDto dto, CancellationToken cancellationToken = default);
    Task<AppointmentResponseDto> UpdateStatusAsync(Guid id, AppointmentStatusUpdateDto dto, CancellationToken cancellationToken = default);
    Task CancelAsync(Guid id, string? reason, CancellationToken cancellationToken = default);
}
