using FluentValidation;
using HospitalManagement.Application.DTOs.Appointment;

namespace HospitalManagement.Application.Validators;

public class AppointmentCreateValidator : AbstractValidator<AppointmentCreateDto>
{
    public AppointmentCreateValidator()
    {
        RuleFor(x => x.PatientId).NotEmpty();
        RuleFor(x => x.DoctorId).NotEmpty();
        RuleFor(x => x.AppointmentDate).GreaterThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow));
        RuleFor(x => x.ReasonForVisit).NotEmpty().MaximumLength(500);
    }
}
