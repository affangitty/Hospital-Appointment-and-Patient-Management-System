using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Billing;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces;

public interface IBillingService
{
    Task<PagedResult<BillingResponseDto>> GetAllAsync(PaginationParams pagination, BillingStatus? status, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken = default);
    Task<BillingResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<IEnumerable<BillingResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default);
    Task<BillingResponseDto?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default);
    Task<BillingResponseDto> CreateAsync(BillingCreateDto dto, CancellationToken cancellationToken = default);
    Task<BillingResponseDto> UpdateAsync(Guid id, BillingUpdateDto dto, CancellationToken cancellationToken = default);
    Task<BillingResponseDto> RecordPaymentAsync(Guid id, PaymentRecordDto dto, CancellationToken cancellationToken = default);
    Task<BillingSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default);
}
