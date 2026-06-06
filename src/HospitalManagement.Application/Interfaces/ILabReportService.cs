using HospitalManagement.Application.DTOs.LabReport;
using Microsoft.AspNetCore.Http;

namespace HospitalManagement.Application.Interfaces;

public interface ILabReportService
{
    Task<LabReportResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<IEnumerable<LabReportResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<LabReportResponseDto> CreateAsync(LabReportCreateDto dto, IFormFile? file, CancellationToken cancellationToken = default);
    Task<LabReportResponseDto> UpdateAsync(Guid id, LabReportUpdateDto dto, IFormFile? file, CancellationToken cancellationToken = default);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);
}
