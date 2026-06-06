using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Billing;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/billing")]
public class BillingController : BaseApiController
{
    private readonly IBillingService _billingService;

    public BillingController(IBillingService billingService)
    {
        _billingService = billingService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] BillingStatus? status,
        [FromQuery] DateOnly? fromDate,
        [FromQuery] DateOnly? toDate,
        CancellationToken cancellationToken)
    {
        var result = await _billingService.GetAllAsync(pagination, status, fromDate, toDate, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _billingService.GetByIdAsync(id, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("patient/{patientId:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<IActionResult> GetByPatient(Guid patientId, CancellationToken cancellationToken)
    {
        var result = await _billingService.GetByPatientIdAsync(patientId, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("appointment/{appointmentId:guid}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> GetByAppointment(Guid appointmentId, CancellationToken cancellationToken)
    {
        var result = await _billingService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Create([FromBody] BillingCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _billingService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Update(Guid id, [FromBody] BillingUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _billingService.UpdateAsync(id, dto, cancellationToken);
        return OkResponse(result, "Bill updated successfully");
    }

    [HttpPatch("{id:guid}/payment")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> RecordPayment(Guid id, [FromBody] PaymentRecordDto dto, CancellationToken cancellationToken)
    {
        var result = await _billingService.RecordPaymentAsync(id, dto, cancellationToken);
        return OkResponse(result, "Payment recorded successfully");
    }

    [HttpGet("summary")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _billingService.GetSummaryAsync(cancellationToken);
        return OkResponse(result);
    }
}
