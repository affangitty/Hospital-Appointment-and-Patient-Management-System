using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class BillingRepository : GenericRepository<Bill>, IBillingRepository
{
    public BillingRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Bill?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(b => b.Patient).ThenInclude(p => p.User)
            .Include(b => b.Appointment)
            .FirstOrDefaultAsync(b => b.Id == id, cancellationToken);

    public async Task<Bill?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(b => b.Patient).ThenInclude(p => p.User)
            .Include(b => b.Appointment)
            .FirstOrDefaultAsync(b => b.AppointmentId == appointmentId, cancellationToken);

    public async Task<IEnumerable<Bill>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(b => b.Appointment)
            .Where(b => b.PatientId == patientId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync(cancellationToken);

    public async Task<PagedResult<Bill>> GetPagedWithFiltersAsync(
        PaginationParams pagination,
        BillingStatus? status = null,
        DateOnly? fromDate = null,
        DateOnly? toDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(b => b.Patient).ThenInclude(p => p.User)
            .Include(b => b.Appointment)
            .AsQueryable();

        if (status.HasValue)
            query = query.Where(b => b.Status == status.Value);

        if (fromDate.HasValue)
            query = query.Where(b => DateOnly.FromDateTime(b.CreatedAt) >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(b => DateOnly.FromDateTime(b.CreatedAt) <= toDate.Value);

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(b =>
                b.BillNumber.ToLower().Contains(search) ||
                b.Patient.User.FullName.ToLower().Contains(search));
        }

        query = pagination.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(b => b.CreatedAt)
            : query.OrderByDescending(b => b.CreatedAt);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Bill>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(cancellationToken);
}
