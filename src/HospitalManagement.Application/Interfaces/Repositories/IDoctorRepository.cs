using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<Doctor?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Doctor?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<Doctor>> GetPagedWithSearchAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<IEnumerable<string>> GetSpecializationsAsync(CancellationToken cancellationToken = default);
    Task<bool> RegistrationNumberExistsAsync(string registrationNumber, CancellationToken cancellationToken = default);
}
