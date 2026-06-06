using HospitalManagement.Domain.Entities;
using HospitalManagement.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HospitalManagement.Infrastructure.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(ApplicationDbContext context, ILogger logger)
    {
        if (await context.Users.AnyAsync())
        {
            logger.LogInformation("Database already seeded. Skipping.");
            return;
        }

        logger.LogInformation("Seeding database...");

        var admin = new User
        {
            FullName = "System Administrator",
            Email = "admin@hospital.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
            Role = UserRole.Admin,
            PhoneNumber = "9999990001",
            IsActive = true
        };

        var receptionist = new User
        {
            FullName = "Jane Receptionist",
            Email = "receptionist@hospital.com",
            PasswordHash = BCrypt.Net.BCrypt.HashPassword("Reception@123"),
            Role = UserRole.Receptionist,
            PhoneNumber = "9999990002",
            IsActive = true
        };

        var doctorUsers = new[]
        {
            new User { FullName = "Dr. John Smith", Email = "dr.smith@hospital.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor@123"), Role = UserRole.Doctor, PhoneNumber = "9999990003", IsActive = true },
            new User { FullName = "Dr. Sarah Johnson", Email = "dr.johnson@hospital.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor@123"), Role = UserRole.Doctor, PhoneNumber = "9999990004", IsActive = true },
            new User { FullName = "Dr. Michael Brown", Email = "dr.brown@hospital.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Doctor@123"), Role = UserRole.Doctor, PhoneNumber = "9999990005", IsActive = true }
        };

        var patientUsers = new[]
        {
            new User { FullName = "Alice Williams", Email = "alice@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient@123"), Role = UserRole.Patient, PhoneNumber = "9999990006", IsActive = true },
            new User { FullName = "Bob Davis", Email = "bob@email.com", PasswordHash = BCrypt.Net.BCrypt.HashPassword("Patient@123"), Role = UserRole.Patient, PhoneNumber = "9999990007", IsActive = true }
        };

        await context.Users.AddRangeAsync(new[] { admin, receptionist }.Concat(doctorUsers).Concat(patientUsers));
        await context.SaveChangesAsync();

        var doctors = new[]
        {
            new Doctor { UserId = doctorUsers[0].Id, RegistrationNumber = "DOC-00001", Specialization = "Cardiology", Department = "Cardiology", Qualification = "MD, FACC", ExperienceYears = 15, ConsultationFee = 500, AvailableDays = "Mon,Wed,Fri", AvailableTimeFrom = new TimeOnly(9, 0), AvailableTimeTo = new TimeOnly(17, 0) },
            new Doctor { UserId = doctorUsers[1].Id, RegistrationNumber = "DOC-00002", Specialization = "Orthopedics", Department = "Orthopedics", Qualification = "MS Ortho", ExperienceYears = 10, ConsultationFee = 400, AvailableDays = "Tue,Thu,Sat", AvailableTimeFrom = new TimeOnly(10, 0), AvailableTimeTo = new TimeOnly(18, 0) },
            new Doctor { UserId = doctorUsers[2].Id, RegistrationNumber = "DOC-00003", Specialization = "General Medicine", Department = "General Medicine", Qualification = "MBBS, MD", ExperienceYears = 8, ConsultationFee = 300, AvailableDays = "Mon,Tue,Wed,Thu,Fri", AvailableTimeFrom = new TimeOnly(8, 0), AvailableTimeTo = new TimeOnly(16, 0) }
        };

        await context.Doctors.AddRangeAsync(doctors);

        var patients = new[]
        {
            new Patient { UserId = patientUsers[0].Id, PatientCode = "PAT-00001", DateOfBirth = new DateOnly(1990, 5, 15), Gender = Gender.Female, BloodGroup = BloodGroup.APositive, Address = "123 Main St, City", EmergencyContactName = "Tom Williams", EmergencyContactPhone = "8888880001", MedicalHistory = "No known allergies" },
            new Patient { UserId = patientUsers[1].Id, PatientCode = "PAT-00002", DateOfBirth = new DateOnly(1985, 8, 22), Gender = Gender.Male, BloodGroup = BloodGroup.OPositive, Address = "456 Oak Ave, City", EmergencyContactName = "Mary Davis", EmergencyContactPhone = "8888880002" }
        };

        await context.Patients.AddRangeAsync(patients);
        await context.SaveChangesAsync();

        logger.LogInformation("Database seeded successfully.");
    }
}
