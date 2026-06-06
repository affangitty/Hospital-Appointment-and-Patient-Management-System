using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class AppointmentRepository : GenericRepository<Appointment>, IAppointmentRepository
{
    public AppointmentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Appointment?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Patient).ThenInclude(p => p.User)
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

    public async Task<PagedResult<Appointment>> GetPagedWithFiltersAsync(
        PaginationParams pagination,
        DateOnly? date = null,
        AppointmentStatus? status = null,
        Guid? doctorId = null,
        CancellationToken cancellationToken = default)
    {
        var query = _dbSet
            .Include(a => a.Patient).ThenInclude(p => p.User)
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .AsQueryable();

        if (date.HasValue)
            query = query.Where(a => a.AppointmentDate == date.Value);

        if (status.HasValue)
            query = query.Where(a => a.Status == status.Value);

        if (doctorId.HasValue)
            query = query.Where(a => a.DoctorId == doctorId.Value);

        if (!string.IsNullOrWhiteSpace(pagination.Search))
        {
            var search = pagination.Search.ToLower();
            query = query.Where(a =>
                a.AppointmentNumber.ToLower().Contains(search) ||
                a.Patient.User.FullName.ToLower().Contains(search) ||
                a.Doctor.User.FullName.ToLower().Contains(search));
        }

        query = pagination.SortOrder.Equals("asc", StringComparison.OrdinalIgnoreCase)
            ? query.OrderBy(a => a.AppointmentDate).ThenBy(a => a.AppointmentTime)
            : query.OrderByDescending(a => a.AppointmentDate).ThenByDescending(a => a.AppointmentTime);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Appointment>
        {
            Items = items,
            TotalCount = totalCount,
            PageNumber = pagination.PageNumber,
            PageSize = pagination.PageSize
        };
    }

    public async Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .Include(a => a.Patient).ThenInclude(p => p.User)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Patient).ThenInclude(p => p.User)
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .Where(a => a.DoctorId == doctorId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync(cancellationToken);

    public async Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateOnly date, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Where(a => a.DoctorId == doctorId &&
                        a.AppointmentDate == date &&
                        a.Status != AppointmentStatus.Cancelled)
            .ToListAsync(cancellationToken);

    public async Task<int> GetCountAsync(CancellationToken cancellationToken = default) =>
        await _dbSet.CountAsync(cancellationToken);

    public async Task<bool> HasConflictAsync(Guid doctorId, DateOnly date, TimeOnly time, Guid? excludeId = null, CancellationToken cancellationToken = default)
    {
        var query = _dbSet.Where(a =>
            a.DoctorId == doctorId &&
            a.AppointmentDate == date &&
            a.AppointmentTime == time &&
            a.Status != AppointmentStatus.Cancelled);

        if (excludeId.HasValue)
            query = query.Where(a => a.Id != excludeId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<IEnumerable<Appointment>> GetAppointmentsForReminderAsync(DateOnly date, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(a => a.Patient).ThenInclude(p => p.User)
            .Include(a => a.Doctor).ThenInclude(d => d.User)
            .Where(a => a.AppointmentDate == date &&
                        (a.Status == AppointmentStatus.Scheduled || a.Status == AppointmentStatus.Confirmed))
            .ToListAsync(cancellationToken);
}
