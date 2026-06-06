using HospitalManagement.Domain.Common;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;

namespace HospitalManagement.Application.Interfaces.Repositories;

public interface IAppointmentRepository : IGenericRepository<Appointment>
{
    Task<Appointment?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<Appointment>> GetPagedWithFiltersAsync(
        PaginationParams pagination,
        DateOnly? date = null,
        AppointmentStatus? status = null,
        Guid? doctorId = null,
        CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByPatientIdAsync(Guid patientId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByDoctorIdAsync(Guid doctorId, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetByDoctorAndDateAsync(Guid doctorId, DateOnly date, CancellationToken cancellationToken = default);
    Task<int> GetCountAsync(CancellationToken cancellationToken = default);
    Task<bool> HasConflictAsync(Guid doctorId, DateOnly date, TimeOnly time, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<IEnumerable<Appointment>> GetAppointmentsForReminderAsync(DateOnly date, CancellationToken cancellationToken = default);
}
