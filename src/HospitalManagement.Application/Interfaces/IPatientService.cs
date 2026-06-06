using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Patient;

namespace HospitalManagement.Application.Interfaces;

public interface IPatientService
{
    Task<PagedResult<PatientResponseDto>> GetAllAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<PatientResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<IEnumerable<PatientResponseDto>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<PatientResponseDto> CreateAsync(PatientCreateDto dto, CancellationToken cancellationToken = default);
    Task<PatientResponseDto> UpdateAsync(Guid id, PatientUpdateDto dto, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
