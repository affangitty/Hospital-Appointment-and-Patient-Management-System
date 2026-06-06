using AutoMapper;
using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Doctor;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;

namespace HospitalManagement.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly IDoctorRepository _doctorRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public DoctorService(
        IDoctorRepository doctorRepository,
        IAppointmentRepository appointmentRepository,
        IUserRepository userRepository,
        IMapper mapper)
    {
        _doctorRepository = doctorRepository;
        _appointmentRepository = appointmentRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<DoctorResponseDto>> GetAllAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var result = await _doctorRepository.GetPagedWithSearchAsync(pagination, cancellationToken);
        return new PagedResult<DoctorResponseDto>
        {
            Items = _mapper.Map<IEnumerable<DoctorResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<DoctorResponseDto> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdWithUserAsync(id, cancellationToken)
            ?? throw new NotFoundException("Doctor", id);
        return _mapper.Map<DoctorResponseDto>(doctor);
    }

    public async Task<IEnumerable<string>> GetSpecializationsAsync(CancellationToken cancellationToken = default) =>
        await _doctorRepository.GetSpecializationsAsync(cancellationToken);

    public async Task<DoctorAvailabilityDto> GetAvailabilityAsync(Guid doctorId, DateOnly date, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdAsync(doctorId, cancellationToken)
            ?? throw new NotFoundException("Doctor", doctorId);

        var dayName = date.ToString("ddd");
        var availableDays = doctor.AvailableDays.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var isDayAvailable = availableDays.Any(d => d.Equals(dayName, StringComparison.OrdinalIgnoreCase));

        var appointments = await _appointmentRepository.GetByDoctorAndDateAsync(doctorId, date, cancellationToken);

        return new DoctorAvailabilityDto
        {
            DoctorId = doctorId,
            Date = date,
            IsAvailable = isDayAvailable,
            BookedSlots = appointments.Select(a => a.AppointmentTime).ToList()
        };
    }

    public async Task<DoctorResponseDto> CreateAsync(DoctorCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.EmailExistsAsync(dto.Email, cancellationToken))
            throw new DuplicateException("Email is already registered.");

        if (await _doctorRepository.RegistrationNumberExistsAsync(dto.RegistrationNumber, cancellationToken))
            throw new DuplicateException("Registration number already exists.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Doctor,
            PhoneNumber = dto.PhoneNumber,
            IsActive = true
        };

        await _userRepository.AddAsync(user, cancellationToken);

        var doctor = new Doctor
        {
            UserId = user.Id,
            RegistrationNumber = dto.RegistrationNumber,
            Specialization = dto.Specialization,
            Department = dto.Department,
            Qualification = dto.Qualification,
            ExperienceYears = dto.ExperienceYears,
            ConsultationFee = dto.ConsultationFee,
            AvailableDays = dto.AvailableDays,
            AvailableTimeFrom = dto.AvailableTimeFrom,
            AvailableTimeTo = dto.AvailableTimeTo
        };

        await _doctorRepository.AddAsync(doctor, cancellationToken);
        doctor.User = user;
        return _mapper.Map<DoctorResponseDto>(doctor);
    }

    public async Task<DoctorResponseDto> UpdateAsync(Guid id, DoctorUpdateDto dto, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByIdWithUserAsync(id, cancellationToken)
            ?? throw new NotFoundException("Doctor", id);

        if (currentUserRole == UserRole.Doctor.ToString() && doctor.UserId != currentUserId)
            throw new UnauthorizedAccessException("You can only update your own profile.");

        if (!string.IsNullOrWhiteSpace(dto.FullName)) doctor.User.FullName = dto.FullName;
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) doctor.User.PhoneNumber = dto.PhoneNumber;
        if (!string.IsNullOrWhiteSpace(dto.Specialization)) doctor.Specialization = dto.Specialization;
        if (!string.IsNullOrWhiteSpace(dto.Department)) doctor.Department = dto.Department;
        if (!string.IsNullOrWhiteSpace(dto.Qualification)) doctor.Qualification = dto.Qualification;
        if (dto.ExperienceYears.HasValue) doctor.ExperienceYears = dto.ExperienceYears.Value;
        if (dto.ConsultationFee.HasValue) doctor.ConsultationFee = dto.ConsultationFee.Value;
        if (!string.IsNullOrWhiteSpace(dto.AvailableDays)) doctor.AvailableDays = dto.AvailableDays;
        if (dto.AvailableTimeFrom.HasValue) doctor.AvailableTimeFrom = dto.AvailableTimeFrom.Value;
        if (dto.AvailableTimeTo.HasValue) doctor.AvailableTimeTo = dto.AvailableTimeTo.Value;

        await _userRepository.UpdateAsync(doctor.User, cancellationToken);
        await _doctorRepository.UpdateAsync(doctor, cancellationToken);
        return _mapper.Map<DoctorResponseDto>(doctor);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await _doctorRepository.ExistsAsync(id, cancellationToken))
            throw new NotFoundException("Doctor", id);

        await _doctorRepository.DeleteAsync(id, cancellationToken);
    }
}
