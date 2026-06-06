using AutoMapper;
using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;

namespace HospitalManagement.Application.Services;

public class PatientService : IPatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IUserRepository _userRepository;
    private readonly IMapper _mapper;

    public PatientService(IPatientRepository patientRepository, IUserRepository userRepository, IMapper mapper)
    {
        _patientRepository = patientRepository;
        _userRepository = userRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<PatientResponseDto>> GetAllAsync(PaginationParams pagination, CancellationToken cancellationToken = default)
    {
        var result = await _patientRepository.GetPagedWithSearchAsync(pagination, cancellationToken);
        return new PagedResult<PatientResponseDto>
        {
            Items = _mapper.Map<IEnumerable<PatientResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<PatientResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdWithUserAsync(id, cancellationToken)
            ?? throw new NotFoundException("Patient", id);

        if (currentUserRole == UserRole.Patient.ToString())
        {
            var ownPatient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (ownPatient?.Id != id)
                throw new UnauthorizedAccessException("You can only view your own profile.");
        }

        return _mapper.Map<PatientResponseDto>(patient);
    }

    public async Task<IEnumerable<PatientResponseDto>> SearchAsync(string query, CancellationToken cancellationToken = default)
    {
        var patients = await _patientRepository.SearchAsync(query, cancellationToken);
        return _mapper.Map<IEnumerable<PatientResponseDto>>(patients);
    }

    public async Task<PatientResponseDto> CreateAsync(PatientCreateDto dto, CancellationToken cancellationToken = default)
    {
        if (await _userRepository.EmailExistsAsync(dto.Email, cancellationToken))
            throw new DuplicateException("Email is already registered.");

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Role = UserRole.Patient,
            PhoneNumber = dto.PhoneNumber,
            IsActive = true
        };

        await _userRepository.AddAsync(user, cancellationToken);

        var count = await _patientRepository.GetCountAsync(cancellationToken);
        var patient = new Patient
        {
            UserId = user.Id,
            PatientCode = $"PAT-{(count + 1):D5}",
            DateOfBirth = dto.DateOfBirth,
            Gender = dto.Gender,
            BloodGroup = dto.BloodGroup,
            Address = dto.Address,
            EmergencyContactName = dto.EmergencyContactName,
            EmergencyContactPhone = dto.EmergencyContactPhone,
            MedicalHistory = dto.MedicalHistory
        };

        await _patientRepository.AddAsync(patient, cancellationToken);
        patient.User = user;
        return _mapper.Map<PatientResponseDto>(patient);
    }

    public async Task<PatientResponseDto> UpdateAsync(Guid id, PatientUpdateDto dto, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var patient = await _patientRepository.GetByIdWithUserAsync(id, cancellationToken)
            ?? throw new NotFoundException("Patient", id);

        if (currentUserRole == UserRole.Patient.ToString() && patient.UserId != currentUserId)
            throw new UnauthorizedAccessException("You can only update your own profile.");

        if (!string.IsNullOrWhiteSpace(dto.FullName)) patient.User.FullName = dto.FullName;
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) patient.User.PhoneNumber = dto.PhoneNumber;
        if (dto.DateOfBirth.HasValue) patient.DateOfBirth = dto.DateOfBirth.Value;
        if (dto.Gender.HasValue) patient.Gender = dto.Gender.Value;
        if (dto.BloodGroup.HasValue) patient.BloodGroup = dto.BloodGroup.Value;
        if (!string.IsNullOrWhiteSpace(dto.Address)) patient.Address = dto.Address;
        if (!string.IsNullOrWhiteSpace(dto.EmergencyContactName)) patient.EmergencyContactName = dto.EmergencyContactName;
        if (!string.IsNullOrWhiteSpace(dto.EmergencyContactPhone)) patient.EmergencyContactPhone = dto.EmergencyContactPhone;
        if (dto.MedicalHistory is not null) patient.MedicalHistory = dto.MedicalHistory;

        await _userRepository.UpdateAsync(patient.User, cancellationToken);
        await _patientRepository.UpdateAsync(patient, cancellationToken);
        return _mapper.Map<PatientResponseDto>(patient);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await _patientRepository.ExistsAsync(id, cancellationToken))
            throw new NotFoundException("Patient", id);

        await _patientRepository.DeleteAsync(id, cancellationToken);
    }
}
