using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/patients")]
public class PatientsController : BaseApiController
{
    private readonly IPatientService _patientService;

    public PatientsController(IPatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var result = await _patientService.GetAllAsync(pagination, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Doctor,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _patientService.GetByIdAsync(id, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("search")]
    [Authorize(Roles = "Admin,Receptionist,Doctor")]
    public async Task<IActionResult> Search([FromQuery] string q, CancellationToken cancellationToken)
    {
        var result = await _patientService.SearchAsync(q, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Receptionist")]
    public async Task<IActionResult> Create([FromBody] PatientCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _patientService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PatientUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _patientService.UpdateAsync(id, dto, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result, "Patient updated successfully");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _patientService.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Patient deleted successfully");
    }
}
