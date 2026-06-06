using System.Net;
using System.Text.Json;
using FluentValidation;
using HospitalManagement.Application.Common;
using HospitalManagement.Domain.Exceptions;

namespace HospitalManagement.API.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, message, errors) = exception switch
        {
            NotFoundException notFound => (HttpStatusCode.NotFound, notFound.Message, (List<string>?)null),
            UnauthorizedAccessException unauthorized => (HttpStatusCode.Unauthorized, unauthorized.Message, (List<string>?)null),
            ValidationException validation => (HttpStatusCode.BadRequest, "Validation failed",
                validation.Errors.Select(e => e.ErrorMessage).ToList()),
            BusinessException business => (HttpStatusCode.BadRequest, business.Message, (List<string>?)null),
            DuplicateException duplicate => (HttpStatusCode.Conflict, duplicate.Message, (List<string>?)null),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.", (List<string>?)null)
        };

        if (statusCode == HttpStatusCode.InternalServerError)
            _logger.LogError(exception, "Unhandled exception occurred");
        else
            _logger.LogWarning(exception, "Handled exception: {Message}", message);

        context.Response.ContentType = "application/json";
        context.Response.StatusCode = (int)statusCode;

        var response = ApiResponse<object>.FailResult(message, errors);
        var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(json);
    }
}
