using AutoMapper;
using HospitalManagement.Application.DTOs.LabReport;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;

namespace HospitalManagement.Application.Services;

public class LabReportService : ILabReportService
{
    private static readonly string[] AllowedExtensions = { ".pdf", ".jpg", ".jpeg", ".png" };
    private const long MaxFileSize = 10 * 1024 * 1024;

    private readonly ILabReportRepository _labReportRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IDoctorRepository _doctorRepository;
    private readonly IMapper _mapper;

    public LabReportService(
        ILabReportRepository labReportRepository,
        IPatientRepository patientRepository,
        IDoctorRepository doctorRepository,
        IMapper mapper)
    {
        _labReportRepository = labReportRepository;
        _patientRepository = patientRepository;
        _doctorRepository = doctorRepository;
        _mapper = mapper;
    }

    public async Task<LabReportResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var report = await _labReportRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("LabReport", id);

        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != report.PatientId)
                throw new UnauthorizedAccessException("You can only view your own lab reports.");
        }

        return _mapper.Map<LabReportResponseDto>(report);
    }

    public async Task<IEnumerable<LabReportResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != patientId)
                throw new UnauthorizedAccessException("You can only view your own lab reports.");
        }

        var reports = await _labReportRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return _mapper.Map<IEnumerable<LabReportResponseDto>>(reports);
    }

    public async Task<LabReportResponseDto> CreateAsync(LabReportCreateDto dto, IFormFile? file, CancellationToken cancellationToken = default)
    {
        if (!await _patientRepository.ExistsAsync(dto.PatientId, cancellationToken))
            throw new NotFoundException("Patient", dto.PatientId);

        if (!await _doctorRepository.ExistsAsync(dto.DoctorId, cancellationToken))
            throw new NotFoundException("Doctor", dto.DoctorId);

        var report = new LabReport
        {
            PatientId = dto.PatientId,
            AppointmentId = dto.AppointmentId,
            DoctorId = dto.DoctorId,
            TestName = dto.TestName,
            TestDate = dto.TestDate,
            Result = dto.Result,
            Remarks = dto.Remarks
        };

        if (file is not null)
            await SaveFileAsync(report, file, cancellationToken);

        await _labReportRepository.AddAsync(report, cancellationToken);
        return _mapper.Map<LabReportResponseDto>(
            await _labReportRepository.GetByIdWithDetailsAsync(report.Id, cancellationToken));
    }

    public async Task<LabReportResponseDto> UpdateAsync(Guid id, LabReportUpdateDto dto, IFormFile? file, CancellationToken cancellationToken = default)
    {
        var report = await _labReportRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("LabReport", id);

        if (!string.IsNullOrWhiteSpace(dto.TestName)) report.TestName = dto.TestName;
        if (dto.TestDate.HasValue) report.TestDate = dto.TestDate.Value;
        if (dto.Result is not null) report.Result = dto.Result;
        if (dto.Remarks is not null) report.Remarks = dto.Remarks;

        if (file is not null)
            await SaveFileAsync(report, file, cancellationToken);

        await _labReportRepository.UpdateAsync(report, cancellationToken);
        return _mapper.Map<LabReportResponseDto>(report);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        if (!await _labReportRepository.ExistsAsync(id, cancellationToken))
            throw new NotFoundException("LabReport", id);

        await _labReportRepository.DeleteAsync(id, cancellationToken);
    }

    private static async Task SaveFileAsync(LabReport report, IFormFile file, CancellationToken cancellationToken)
    {
        if (file.Length > MaxFileSize)
            throw new BusinessException("File size exceeds the 10 MB limit.");

        var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(extension))
            throw new BusinessException("Invalid file type. Allowed: .pdf, .jpg, .jpeg, .png");

        var uploadDir = Path.Combine("wwwroot", "uploads", "lab-reports", report.PatientId.ToString());
        Directory.CreateDirectory(uploadDir);

        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadDir, fileName);

        await using var stream = new FileStream(filePath, FileMode.Create);
        await file.CopyToAsync(stream, cancellationToken);

        report.FilePath = $"/uploads/lab-reports/{report.PatientId}/{fileName}";
        report.FileOriginalName = file.FileName;
        report.FileSizeBytes = file.Length;
    }
}
