using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class LabReportRepository : GenericRepository<LabReport>, ILabReportRepository
{
    public LabReportRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<LabReport?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(l => l.Patient).ThenInclude(p => p.User)
            .Include(l => l.Doctor).ThenInclude(d => d.User)
            .Include(l => l.Appointment)
            .FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

    public async Task<IEnumerable<LabReport>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(l => l.Doctor).ThenInclude(d => d.User)
            .Where(l => l.PatientId == patientId)
            .OrderByDescending(l => l.TestDate)
            .ToListAsync(cancellationToken);
}
