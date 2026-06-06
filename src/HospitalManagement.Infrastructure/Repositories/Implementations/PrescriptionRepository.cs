using HospitalManagement.Domain.Entities;
using HospitalManagement.Infrastructure.Data;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagement.Infrastructure.Repositories.Implementations;

public class PrescriptionRepository : GenericRepository<Prescription>, IPrescriptionRepository
{
    public PrescriptionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Prescription?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Items)
            .Include(p => p.Doctor).ThenInclude(d => d.User)
            .Include(p => p.Patient).ThenInclude(pt => pt.User)
            .Include(p => p.Appointment)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

    public async Task<Prescription?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Items)
            .Include(p => p.Doctor).ThenInclude(d => d.User)
            .Include(p => p.Patient).ThenInclude(pt => pt.User)
            .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId, cancellationToken);

    public async Task<IEnumerable<Prescription>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default) =>
        await _dbSet
            .Include(p => p.Items)
            .Include(p => p.Doctor).ThenInclude(d => d.User)
            .Where(p => p.PatientId == patientId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
}
