using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class PatientRepository : GenericRepository<Patient>, IPatientRepository
{
    public PatientRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Patient?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet.Include(p => p.User).FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Patient?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbSet.Include(p => p.User).FirstOrDefaultAsync(p => p.UserId == userId, cancellationToken);

    public async Task<PagedResult<Patient>> GetPagedWithSearchAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Include(p => p.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(p =>
                p.User.FullName.ToLower().Contains(search) ||
                p.PatientCode.ToLower().Contains(search) ||
                p.User.PhoneNumber.Contains(search) ||
                p.User.Email.ToLower().Contains(search));
        }

        query = ApplySorting(query, pagination);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Patient>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<IEnumerable<Patient>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var search = query.ToLower();
        return await _dbSet
            .Include(p => p.User)
            .Where(p =>
                p.User.FullName.ToLower().Contains(search) ||
                p.PatientCode.ToLower().Contains(search) ||
                p.User.PhoneNumber.Contains(search))
            .Take(20)
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(cancellationToken);

    private static IQueryable<Patient> ApplySorting(IQueryable<Patient> query, PaginationParams pagination)
    {
        var isAsc = pagination.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase);
        return pagination.SortBy.ToLower() switch
        {
            "fullname" => isAsc ? query.OrderBy(p => p.User.FullName) : query.OrderByDescending(p => p.User.FullName),
            "patientcode" => isAsc ? query.OrderBy(p => p.PatientCode) : query.OrderByDescending(p => p.PatientCode),
            _ => isAsc ? query.OrderBy(p => p.CreatedAt) : query.OrderByDescending(p => p.CreatedAt)
        };
    }
}
