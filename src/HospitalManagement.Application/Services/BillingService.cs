using AutoMapper;
using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Billing;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using HospitalManagement.Domain.Exceptions;
using HospitalManagement.Application.Interfaces.Repositories;

namespace HospitalManagement.Application.Services;

public class BillingService : IBillingService
{
    private readonly IBillingRepository _billingRepository;
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IMapper _mapper;

    public BillingService(
        IBillingRepository billingRepository,
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IMapper mapper)
    {
        _billingRepository = billingRepository;
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<BillingResponseDto>> GetAllAsync(
        PaginationParams pagination, BillingStatus? status, DateOnly? fromDate, DateOnly? toDate, CancellationToken cancellationToken = default)
    {
        var result = await _billingRepository.GetPagedWithFiltersAsync(pagination, status, fromDate, toDate, cancellationToken);
        return new PagedResult<BillingResponseDto>
        {
            Items = _mapper.Map<IEnumerable<BillingResponseDto>>(result.Items),
            TotalCount = result.TotalCount,
            PageNumber = result.PageNumber,
            PageSize = result.PageSize
        };
    }

    public async Task<BillingResponseDto> GetByIdAsync(Guid id, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        var bill = await _billingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Bill", id);

        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != bill.PatientId)
                throw new UnauthorizedAccessException("You can only view your own bills.");
        }

        return _mapper.Map<BillingResponseDto>(bill);
    }

    public async Task<IEnumerable<BillingResponseDto>> GetByPatientIdAsync(Guid patientId, Guid currentUserId, string currentUserRole, CancellationToken cancellationToken = default)
    {
        if (currentUserRole == UserRole.Patient.ToString())
        {
            var patient = await _patientRepository.GetByUserIdAsync(currentUserId, cancellationToken);
            if (patient?.Id != patientId)
                throw new UnauthorizedAccessException("You can only view your own bills.");
        }

        var bills = await _billingRepository.GetByPatientIdAsync(patientId, cancellationToken);
        return _mapper.Map<IEnumerable<BillingResponseDto>>(bills);
    }

    public async Task<BillingResponseDto?> GetByAppointmentIdAsync(Guid appointmentId, CancellationToken cancellationToken = default)
    {
        var bill = await _billingRepository.GetByAppointmentIdAsync(appointmentId, cancellationToken);
        return bill is null ? null : _mapper.Map<BillingResponseDto>(bill);
    }

    public async Task<BillingResponseDto> CreateAsync(BillingCreateDto dto, CancellationToken cancellationToken = default)
    {
        var appointment = await _appointmentRepository.GetByIdWithDetailsAsync(dto.AppointmentId, cancellationToken)
            ?? throw new NotFoundException("Appointment", dto.AppointmentId);

        var existing = await _billingRepository.GetByAppointmentIdAsync(dto.AppointmentId, cancellationToken);
        if (existing is not null)
            throw new DuplicateException("A bill already exists for this appointment.");

        var count = await _billingRepository.GetCountAsync(cancellationToken);
        var bill = new Bill
        {
            BillNumber = $"BILL-{(count + 1):D5}",
            AppointmentId = dto.AppointmentId,
            PatientId = appointment.PatientId,
            ConsultationFee = dto.ConsultationFee,
            MedicineFee = dto.MedicineFee,
            LabFee = dto.LabFee,
            OtherCharges = dto.OtherCharges,
            Discount = dto.Discount,
            Status = BillingStatus.Pending
        };

        await _billingRepository.AddAsync(bill, cancellationToken);
        return _mapper.Map<BillingResponseDto>(
            await _billingRepository.GetByIdWithDetailsAsync(bill.Id, cancellationToken));
    }

    public async Task<BillingResponseDto> UpdateAsync(Guid id, BillingUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var bill = await _billingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Bill", id);

        if (bill.Status == BillingStatus.Paid || bill.Status == BillingStatus.Cancelled)
            throw new BusinessException("Cannot update a paid or cancelled bill.");

        if (dto.ConsultationFee.HasValue) bill.ConsultationFee = dto.ConsultationFee.Value;
        if (dto.MedicineFee.HasValue) bill.MedicineFee = dto.MedicineFee.Value;
        if (dto.LabFee.HasValue) bill.LabFee = dto.LabFee.Value;
        if (dto.OtherCharges.HasValue) bill.OtherCharges = dto.OtherCharges.Value;
        if (dto.Discount.HasValue) bill.Discount = dto.Discount.Value;

        await _billingRepository.UpdateAsync(bill, cancellationToken);
        return _mapper.Map<BillingResponseDto>(bill);
    }

    public async Task<BillingResponseDto> RecordPaymentAsync(Guid id, PaymentRecordDto dto, CancellationToken cancellationToken = default)
    {
        var bill = await _billingRepository.GetByIdWithDetailsAsync(id, cancellationToken)
            ?? throw new NotFoundException("Bill", id);

        if (bill.Status == BillingStatus.Cancelled)
            throw new BusinessException("Cannot record payment for a cancelled bill.");

        bill.PaidAmount += dto.PaidAmount;
        bill.PaymentMethod = dto.PaymentMethod;
        bill.PaymentDate = DateTime.UtcNow;

        if (bill.PaidAmount >= bill.TotalAmount)
        {
            bill.Status = BillingStatus.Paid;
            bill.PaidAmount = bill.TotalAmount;
        }
        else if (bill.PaidAmount > 0)
        {
            bill.Status = BillingStatus.Partial;
        }

        await _billingRepository.UpdateAsync(bill, cancellationToken);
        return _mapper.Map<BillingResponseDto>(bill);
    }

    public async Task<BillingSummaryDto> GetSummaryAsync(CancellationToken cancellationToken = default)
    {
        var bills = await _billingRepository.GetAllAsync(cancellationToken);
        var billList = bills.ToList();

        return new BillingSummaryDto
        {
            TotalRevenue = billList.Where(b => b.Status == BillingStatus.Paid).Sum(b => b.TotalAmount),
            PendingAmount = billList.Where(b => b.Status is BillingStatus.Pending or BillingStatus.Partial)
                .Sum(b => b.TotalAmount - b.PaidAmount),
            PaidAmount = billList.Sum(b => b.PaidAmount),
            TotalBills = billList.Count,
            PendingBills = billList.Count(b => b.Status is BillingStatus.Pending or BillingStatus.Partial),
            PaidBills = billList.Count(b => b.Status == BillingStatus.Paid)
        };
    }
}
