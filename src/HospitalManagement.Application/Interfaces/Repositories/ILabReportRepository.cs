using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface ILabReportRepository : IGenericRepository<LabReport>
{
    Task<LabReport?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<LabReport>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
}
