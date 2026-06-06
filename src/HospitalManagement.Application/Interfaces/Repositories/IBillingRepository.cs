using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface IBillingRepository : IGenericRepository<Bill>
{
    Task<Bill?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Bill?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Bill>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<PagedResult<Bill>> GetPagedWithFiltersAsync(
        PaginationParams pagination,
        BillingStatus? status = null,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
}
