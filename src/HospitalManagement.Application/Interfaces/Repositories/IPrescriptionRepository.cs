using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface IPrescriptionRepository : IGenericRepository<Prescription>
{
    Task<Prescription?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Prescription?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Prescription>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
