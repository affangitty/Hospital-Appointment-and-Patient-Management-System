using HospitalManagement.Application.DTOs.LabReport;
using HospitalManagement.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[Route("api/lab-reports")]
public class LabReportsController : BaseApiController
{
    private readonly ILabReportService _labReportService;

    public LabReportsController(ILabReportService labReportService)
    {
        _labReportService = labReportService;
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Admin,Doctor,Patient")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        var result = await _labReportService.GetByIdAsync(id, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpGet("patient/{patientId:guid}")]
    [Authorize(Roles = "Admin,Doctor,Patient")]
    public async Task<IActionResult> GetByPatient(Guid patientId, CancellationToken cancellationToken)
    {
        var result = await _labReportService.GetByPatientIdAsync(patientId, CurrentUserId, CurrentUserRole, cancellationToken);
        return OkResponse(result);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Doctor,Receptionist")]
    public async Task<IActionResult> Create([FromForm] LabReportCreateDto dto, IFormFile? file, CancellationToken cancellationToken)
    {
        var result = await _labReportService.CreateAsync(dto, file, cancellationToken);
        return CreatedResponse(nameof(GetById), new { id = result.Id }, result);
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin,Doctor")]
    public async Task<IActionResult> Update(Guid id, [FromForm] LabReportUpdateDto dto, IFormFile? file, CancellationToken cancellationToken)
    {
        var result = await _labReportService.UpdateAsync(id, dto, file, cancellationToken);
        return OkResponse(result, "Lab report updated successfully");
    }

    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "AdminOnly")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        await _labReportService.DeleteAsync(id, cancellationToken);
        return OkResponse<object?>(null, "Lab report deleted successfully");
    }
}
