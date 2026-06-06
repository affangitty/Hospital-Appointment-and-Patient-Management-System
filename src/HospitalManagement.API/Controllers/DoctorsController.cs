using HospitalManagement.Domain.Common;
using HospitalManagement.Application.DTOs.Doctor;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/doctors")]
public class DoctorsController : BaseApiController
{
    private readonly IDoctorService _doctorService;

    public DoctorsController(IDoctorService doctorService)
    {
        _doctorService = doctorService;
    }

    [HttpGet]
    [Authorize(Policy = "MedicalStaff")]
    public async Task<IActionResult> GetAll([FromQuery] PaginationParams pagination, CancellationToken cancellationToken)
    {
        var result = await _doctorService.GetAllAsync(pagination, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Receptionist,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _doctorService.GetByIdAsync(id, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("specializations")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSpecializations(CancellationToken cancellationToken)
    {
        var result = await _doctorService.GetSpecializationsAsync(cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("{id:guid}/availability")]
    [AllowAnonymous]
    public async Task<IActionResult> GetAvailability(Guid id, [FromQuery] DateOnly date, CancellationToken cancellationToken)
    {
        var result = await _doctorService.GetAvailabilityAsync(id, date, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Create([FromBody] DoctorCreateDto dto, CancellationToken cancellationToken)
    {
        var result = await _doctorService.CreateAsync(dto, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Update(Guid id, [FromBody] DoctorUpdateDto dto, CancellationToken cancellationToken)
    {
        var result = await _doctorService.UpdateAsync(id, dto, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result, "Doctor updated successfully");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _doctorService.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Doctor deleted successfully");
    }
}
