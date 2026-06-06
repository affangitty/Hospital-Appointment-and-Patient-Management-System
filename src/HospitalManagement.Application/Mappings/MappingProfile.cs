using AutoMapper;
using HospitalManagement.Application.DTOs.Appointment;
using HospitalManagement.Application.DTOs.Auth;
using HospitalManagement.Application.DTOs.Billing;
using HospitalManagement.Application.DTOs.Doctor;
using HospitalManagement.Application.DTOs.LabReport;
using HospitalManagement.Application.DTOs.Notification;
using HospitalManagement.Application.DTOs.Patient;
using HospitalManagement.Application.DTOs.Prescription;
using HospitalManagement.Domain.Entities;

namespace HospitalManagement.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<User, UserProfileDto>()
            .ForMember(d => d.Role, o => o.MapFrom(s => s.Role.ToString()))
            .ForMember(d => d.DoctorId, o => o.MapFrom(s => s.Doctor != null ? s.Doctor.Id : (Guid?)null))
            .ForMember(d => d.PatientId, o => o.MapFrom(s => s.Patient != null ? s.Patient.Id : (Guid?)null));

        CreateMap<Doctor, DoctorResponseDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.User.PhoneNumber));

        CreateMap<Patient, PatientResponseDto>()
            .ForMember(d => d.FullName, o => o.MapFrom(s => s.User.FullName))
            .ForMember(d => d.Email, o => o.MapFrom(s => s.User.Email))
            .ForMember(d => d.PhoneNumber, o => o.MapFrom(s => s.User.PhoneNumber));

        CreateMap<Appointment, AppointmentResponseDto>()
            .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient.User.FullName))
            .ForMember(d => d.PatientCode, o => o.MapFrom(s => s.Patient.PatientCode))
            .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor.User.FullName))
            .ForMember(d => d.DoctorSpecialization, o => o.MapFrom(s => s.Doctor.Specialization));

        CreateMap<Prescription, PrescriptionResponseDto>()
            .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor.User.FullName))
            .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient.User.FullName));

        CreateMap<PrescriptionItem, PrescriptionItemResponseDto>();
        CreateMap<PrescriptionItemDto, PrescriptionItem>();

        CreateMap<LabReport, LabReportResponseDto>()
            .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient.User.FullName))
            .ForMember(d => d.DoctorName, o => o.MapFrom(s => s.Doctor.User.FullName));

        CreateMap<Bill, BillingResponseDto>()
            .ForMember(d => d.PatientName, o => o.MapFrom(s => s.Patient.User.FullName))
            .ForMember(d => d.AppointmentNumber, o => o.MapFrom(s => s.Appointment.AppointmentNumber))
            .ForMember(d => d.TotalAmount, o => o.MapFrom(s => s.TotalAmount));

        CreateMap<Notification, NotificationResponseDto>();
    }
}
