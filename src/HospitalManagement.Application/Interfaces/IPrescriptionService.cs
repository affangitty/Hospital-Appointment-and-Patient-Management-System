using HospitalManagement.Application.DTOs.Prescription;

namespace HospitalManagement.Application.Interfaces;

public interface IPrescriptionService
{
    Task<PrescriptionResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<IEnumerable<PrescriptionResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<PrescriptionResponseDto?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default);
    Task<PrescriptionResponseDto> CreateAsync(PrescriptionCreateDto dto, Guid doctorUserId, CancellationToken cancellationToken = default);
    Task<PrescriptionResponseDto> UpdateAsync(Guid id, PrescriptionUpdateDto dto, Guid doctorUserId, CancellationToken cancellationToken = default);
}
