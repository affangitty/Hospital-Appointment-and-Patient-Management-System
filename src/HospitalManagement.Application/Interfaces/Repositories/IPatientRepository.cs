using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface IPatientRepository : IGenericRepository<Patient>
{
    Task<Patient?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Patient?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<PagedResult<Patient>> GetPagedWithSearchAsync(PaginationParams pagination, CancellationToken cancellationToken = default);
    Task<IEnumerable<Patient>> SearchAsync(string query, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
}
