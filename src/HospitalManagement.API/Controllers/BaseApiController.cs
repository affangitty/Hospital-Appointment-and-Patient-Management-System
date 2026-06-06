using System.Security.Claims;
using HospitalManagement.Application.Common;
using Microsoft.AspNetCore.Mvc;

namespace HospitalManagement.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class BaseApiController : ControllerBase
{
    protected Guid CurrentUserId =>
        Guid.Parse(User.FindFirstValue("userId") ?? User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected string CurrentUserRole =>
        User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    protected IActionResult OkResponse<T>(T data, string message = "Success") =>
        Ok(ApiResponse<T>.SuccessResult(data, message));

    protected IActionResult CreatedResponse<T>(string actionName, object routeValues, T data, string message = "Created successfully") =>
        CreatedAtAction(actionName, routeValues, ApiResponse<T>.SuccessResult(data, message));
}
