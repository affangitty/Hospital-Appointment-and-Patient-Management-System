using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    public DoctorRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Doctor?> GetByIdWithUserAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet.Include(d => d.User).FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<Doctor?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        await _dbSet.Include(d => d.User).FirstOrDefaultAsync(d => d.UserId == userId, cancellationToken);

    public async Task<PagedResult<Doctor>> GetPagedWithSearchAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Include(d => d.User).AsQueryable();

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(d =>
                d.User.FullName.ToLower().Contains(search) ||
                d.Specialization.ToLower().Contains(search) ||
                d.Department.ToLower().Contains(search) ||
                d.RegistrationNumber.ToLower().Contains(search));
        }

        query = ApplySorting(query, pagination);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Doctor>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<IEnumerable<string>> GetSpecializationsAsync(CancellationToken cancellationToken = default) =>
        await _dbSet.Select(d => d.Specialization).Distinct().OrderBy(s => s).ToListAsync(cancellationToken);

    public async Task<bool> RegistrationNumberExistsAsync(string registrationNumber, CancellationToken cancellationToken = default) =>
        await _dbSet.AnyAsync(d => d.RegistrationNumber == registrationNumber, cancellationToken);

    private static IQueryable<Doctor> ApplySorting(IQueryable<Doctor> query, PaginationParams pagination)
    {
        var isAsc = pagination.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase);
        return pagination.SortBy.ToLower() switch
        {
            "fullname" => isAsc ? query.OrderBy(d => d.User.FullName) : query.OrderByDescending(d => d.User.FullName),
            "specialization" => isAsc ? query.OrderBy(d => d.Specialization) : query.OrderByDescending(d => d.Specialization),
            "department" => isAsc ? query.OrderBy(d => d.Department) : query.OrderByDescending(d => d.Department),
            _ => isAsc ? query.OrderBy(d => d.CreatedAt) : query.OrderByDescending(d => d.CreatedAt)
        };
    }
}
