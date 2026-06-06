using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.Interfaces;
using HospitalManagement.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/appointments")]
public class AppointmentsController : BaseApiController
{
    private readonly IAppointmentService _appointmentService;

    public AppointmentsController(IAppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> GetAll(
        [FromQuery] PaginationParams pagination,
        [FromQuery] DateOnly? date,
        [FromQuery] AppointmentStatus? status,
        [FromQuery] Guid? doctorId,
        CancellationToken cancellationToken)
    {
        var result = await _appointmentService.GetAllAsync(pagination, date, status, doctorId, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _appointmentService.GetByIdAsync(id, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("my")]
    [Authorize(Roles = "Patient")]
    public async Task<IActionResult> GetMyAppointments(CancellationToken cancellationToken)
    {
        var result = await _appointmentService.GetMyAppointmentsAsync(CurrentUserId, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("doctor/{doctorId:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> GetByDoctor(Guid doctorId, CancellationToken cancellationToken)
    {
        var result = await _appointmentService.GetByDoctorIdAsync(doctorId, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<IActionResult> Create([FromBody] AppointmentCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _appointmentService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Update(Guid id, [FromBody] AppointmentUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _appointmentService.UpdateAsync(id, dto, cancellationToken);
        return OkResponse(result, "Appointment updated successfully");
    }

    [HttpPatch("{id:guid}/status")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] AppointmentStatusUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _appointmentService.UpdateStatusAsync(id, dto, cancellationToken);
        return OkResponse(result, "Appointment status updated");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Cancel(Guid id, [FromQuery] string? reason, CancellationToken cancellationToken)
    {
        await _appointmentService.CancelAsync(id, reason, cancellationToken);
        return OkResponse<object?>(null, "Appointment cancelled successfully");
    }
}
