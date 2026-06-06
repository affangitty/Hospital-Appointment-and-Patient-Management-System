using HospitalManagement.Application.DTOs.Prescription;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/prescriptions")]
public class PrescriptionsController : BaseApiController
{
    private readonly IPrescriptionService _prescriptionService;

    public PrescriptionsController(IPrescriptionService prescriptionService)
    {
        _prescriptionService = prescriptionService;
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Doctor,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _prescriptionService.GetByIdAsync(id, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("patient/{patientId:guid}")]
    [Authorize(Roles = "Admin,Doctor,Patient")]
    public async Task<IActionResult> GetByPatient(Guid patientId, CancellationToken cancellationToken)
    {
        var result = await _prescriptionService.GetByPatientIdAsync(patientId, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("appointment/{appointmentId:guid}")]
    [Authorize(Roles = "Admin,Doctor,Patient")]
    public async Task<IActionResult> GetByAppointment(Guid appointmentId, CancellationToken cancellationToken)
    {
        var result = await _prescriptionService.GetByAppointmentIdAsync(appointmentId, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Create([FromBody] PrescriptionCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _prescriptionService.CreateAsync(dto, CurrentUserId, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Doctor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PrescriptionUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _prescriptionService.UpdateAsync(id, dto, CurrentUserId, cancellationToken);
        return OkResponse(result, "Prescription updated successfully");
    }
}
