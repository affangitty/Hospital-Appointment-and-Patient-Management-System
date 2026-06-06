using AutoMapper;
using HospitalManagement.Application.DTOs.Prescription;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;

namespace HospitalManagement.Application.Services;

public class PrescriptionService : IPrescriptionService
{
    private readonly IPrescriptionRepository _prescriptionRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public PrescriptionService(
        IPrescriptionRepository prescriptionRepository,
        IAppointmentRepository appointmentRepository,
        IDoctorRepository doctorRepository,
        IPatientRepository patientRepository,
        IMapper mapper)
    {
        _prescriptionRepository = prescriptionRepository;
        _appointmentRepository = appointmentRepository;
        _doctorRepository = doctorRepository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<PrescriptionResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var prescription = await _prescriptionRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Prescription", id);

        await EnsureAccessAsync(prescription, currentUserId, currentUserRole, cancellationToken);
        return _mapper.Map<PrescriptionResponseDto>(prescription);
    }

    public async Task<IEnumerable<PrescriptionResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Patient.ToString())
        {
            var ownPatient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (ownPatient?.Id != patientId)
                throw new UnauthorizedAccessException("You can only view your own prescriptions.");
        }

        var prescriptions = await _prescriptionRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return _mapper.Map<IEnumerable<PrescriptionResponseDto>>(prescriptions);
    }

    public async Task<PrescriptionResponseDto?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default)
    {
        var prescription = await _prescriptionRepository.GetByAppointmentIdAsync(appointmentId, cancellationToken);
        return prescription is null ? null : _mapper.Map<PrescriptionResponseDto>(prescription);
    }

    public async Task<PrescriptionResponseDto> CreateAsync(PrescriptionCreateDto dto, Guid doctorUserId, CancellationToken cancellationToken = default)
    {
        var doctor = await _doctorRepository.GetByUserIdAsync(doctorUserId, cancellationToken)
            ?? throw new BusinessException("Doctor profile not found for current user.");

        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(dto.AppointmentId, cancellationToken)
            ?? throw new NotFoundException("Appointment", dto.AppointmentId);

        if (appointment.DoctorId != doctor.Id)
            throw new UnauthorizedAccessException("You can only create prescriptions for your own appointments.");

        if (appointment.Status != AppointmentStatus.Completed && appointment.Status != AppointmentStatus.Confirmed)
            throw new BusinessException("Prescription can only be created for confirmed or completed appointments.");

        var existing = await _prescriptionRepository.GetByAppointmentIdAsync(dto.AppointmentId, cancellationToken);
        if (existing is not null)
            throw new DuplicateException("A prescription already exists for this appointment.");

        var prescription = new Prescription
        {
            AppointmentId = dto.AppointmentId,
            DoctorId = doctor.Id,
            PatientId = appointment.PatientId,
            Diagnosis = dto.Diagnosis,
            Notes = dto.Notes,
            FollowUpDate = dto.FollowUpDate,
            Items = dto.Items.Select(i => new PrescriptionItem
            {
                MedicineName = i.MedicineName,
                Dosage = i.Dosage,
                Frequency = i.Frequency,
                DurationDays = i.DurationDays,
                Instructions = i.Instructions
            }).ToList()
        };

        await _prescriptionRepository.AddAsync(prescription, cancellationToken);
        return _mapper.Map<PrescriptionResponseDto>(
            await _prescriptionRepository.GetByIdWithDetailsAsync(prescription.Id, cancellationToken));
    }

    public async Task<PrescriptionResponseDto> UpdateAsync(Guid id, PrescriptionUpdateDto dto, Guid doctorUserId, CancellationToken cancellationToken = default)
    {
        var prescription = await _prescriptionRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Prescription", id);

        var doctor = await _doctorRepository.GetByUserIdAsync(doctorUserId, cancellationToken)
            ?? throw new BusinessException("Doctor profile not found.");

        if (prescription.DoctorId != doctor.Id)
            throw new UnauthorizedAccessException("You can only update your own prescriptions.");

        if (!string.IsNullOrWhiteSpace(dto.Diagnosis)) prescription.Diagnosis = dto.Diagnosis;
        if (dto.Notes is not null) prescription.Notes = dto.Notes;
        if (dto.FollowUpDate.HasValue) prescription.FollowUpDate = dto.FollowUpDate;

        if (dto.Items is not null)
        {
            prescription.Items.Clear();
            foreach (var item in dto.Items)
            {
                prescription.Items.Add(new PrescriptionItem
                {
                    PrescriptionId = prescription.Id,
                    MedicineName = item.MedicineName,
                    Dosage = item.Dosage,
                    Frequency = item.Frequency,
                    DurationDays = item.DurationDays,
                    Instructions = item.Instructions
                });
            }
        }

        await _prescriptionRepository.UpdateAsync(prescription, cancellationToken);
        return _mapper.Map<PrescriptionResponseDto>(prescription);
    }

    private async Task EnsureAccessAsync(Prescription prescription, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken)
    {
        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != prescription.PatientId)
                throw new UnauthorizedAccessException("You can only view your own prescriptions.");
        }
    }
}
