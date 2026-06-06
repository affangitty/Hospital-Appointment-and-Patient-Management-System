using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Doctor;

namespace HospitalManagement.Application.Interfaces;

public interface IDoctorService
{
    Task<PagedResult<DoctorResponseDto>> GetAllAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<DoctorResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetSpecializationsAsync(CancellationToken cancellationToken = default);
    Task<DoctorAvailabilityDto> GetAvailabilityAsync(Guid doctorId, DateOnly date, CancellationToken cancellationToken = default);
    Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto, CancellationToken cancellationToken = default);
    Task<DoctorResponseDto> UpdateAsync(Guid id, DoctorUpdateDto dto, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
