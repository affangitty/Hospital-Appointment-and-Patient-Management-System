# Hospital Management System
# Architecture & Flow Guide

This document explains how the application is structured, how a request travels through the system, and how each major feature works end-to-end.

---

## Table of Contents

1. [High-Level Overview](#1-high-level-overview)
2. [Solution Structure](#2-solution-structure)
3. [Layered Architecture](#3-layered-architecture)
4. [Dependency Injection & Startup](#4-dependency-injection--startup)
5. [HTTP Request Pipeline](#5-http-request-pipeline)
6. [Standard API Response Format](#6-standard-api-response-format)
7. [Authentication & Authorization Flow](#7-authentication--authorization-flow)
8. [Generic Request Flow (CRUD)](#8-generic-request-flow-crud)
9. [Feature Flows](#9-feature-flows)
10. [Database Architecture](#10-database-architecture)
11. [Background Services](#11-background-services)
12. [Cross-Cutting Concerns](#12-cross-cutting-concerns)
13. [How to Trace Any Feature](#13-how-to-trace-any-feature)
14. [Future Extensions](#14-future-extensions)

---

## 1. High-Level Overview

The system is a **layered ASP.NET Core 8 Web API** backed by **PostgreSQL**. A single API process handles all HTTP traffic. The database runs as a separate service (another machine or localhost).

```
┌──────────────────┐         ┌─────────────────────────────┐         ┌──────────────┐
│  Client          │  HTTP   │  HospitalManagement.API     │   SQL   │  PostgreSQL  │
│  (Swagger /      │ ──────► │  + Application              │ ──────► │  Database    │
│   Postman /      │         │  + Infrastructure           │         │              │
│   Angular*)      │ ◄────── │  (single process)           │ ◄────── │              │
└──────────────────┘         └─────────────────────────────┘         └──────────────┘
                                      │
                                      ▼
                             wwwroot/uploads/  (lab report files)

* Angular frontend is planned but not implemented yet.
```

### Architecture type

| Term | Applies? | Explanation |
|------|----------|-------------|
| **Layered architecture** | Yes | Code split into Domain, Application, Infrastructure, API layers |
| **Clean architecture** | Partially | Domain is independent; dependencies point inward |
| **Multi-tier (physical)** | Partially | API and DB can run on separate servers, but there is one API app |
| **Microservices** | No | Single monolithic API |

---

## 2. Solution Structure

```
HospitalManagement/
│
├── src/
│   ├── HospitalManagement.Domain/           ← Core business objects (no dependencies)
│   ├── HospitalManagement.Application/        ← Business logic, DTOs, interfaces
│   ├── HospitalManagement.Infrastructure/     ← Database, repositories, EF Core
│   └── HospitalManagement.API/                ← HTTP entry point, controllers, middleware
│
└── docs/
    ├── Architecture_And_Flow.md               ← This document
    ├── Requirements_Document.md
    ├── ER_Diagram.md
    ├── API_Documentation.md
    └── Deployment.md
```

### Project dependency graph

```
HospitalManagement.API
    ├── references → HospitalManagement.Application
    └── references → HospitalManagement.Infrastructure

HospitalManagement.Infrastructure
    ├── references → HospitalManagement.Application  (implements repository interfaces)
    └── references → HospitalManagement.Domain

HospitalManagement.Application
    └── references → HospitalManagement.Domain

HospitalManagement.Domain
    └── (no project references — pure core)
```

**Rule:** Outer layers depend on inner layers. Domain never depends on anything else.

---

## 3. Layered Architecture

### 3.1 Domain Layer (`HospitalManagement.Domain`)

**Purpose:** Define what the business *is* — not how it is stored or exposed.

| Folder | Contents |
|--------|----------|
| `Entities/` | `User`, `Doctor`, `Patient`, `Appointment`, `Prescription`, `Bill`, `Notification`, etc. |
| `Enums/` | `UserRole`, `AppointmentStatus`, `BillingStatus`, `NotificationType`, etc. |
| `Common/` | `PagedResult<T>`, `PaginationParams` |
| `Exceptions/` | `NotFoundException`, `BusinessException`, `DuplicateException` |

**Key concept — `BaseEntity`:**
Every entity inherits soft-delete and audit fields:

```
Id, CreatedAt, UpdatedAt, IsDeleted
```

---

### 3.2 Application Layer (`HospitalManagement.Application`)

**Purpose:** Business rules, orchestration, and contracts. No HTTP, no SQL.

| Folder | Contents |
|--------|----------|
| `Interfaces/` | Service contracts (`IAuthService`, `IAppointmentService`, …) |
| `Interfaces/Repositories/` | Repository contracts (`IDoctorRepository`, …) |
| `Services/` | Business logic implementations |
| `DTOs/` | Data Transfer Objects — API input/output shapes |
| `Validators/` | FluentValidation rules for incoming DTOs |
| `Mappings/` | AutoMapper profiles (Entity ↔ DTO) |
| `Common/` | `ApiResponse<T>` wrapper |
| `Settings/` | `JwtSettings`, `NotificationSettings` |

**Why DTOs?**
Entities map to database tables. DTOs map to API contracts. They are kept separate so you can change the API without changing the database schema.

---

### 3.3 Infrastructure Layer (`HospitalManagement.Infrastructure`)

**Purpose:** All external concerns — database, file paths, push provider stub.

| Folder | Contents |
|--------|----------|
| `Data/` | `ApplicationDbContext`, `DataSeeder` |
| `Data/Configurations/` | EF Core Fluent API entity configs |
| `Repositories/Implementations/` | Concrete repository classes |
| `Services/` | `LoggingPushNotificationProvider` (Azure-ready stub) |
| `Migrations/` | EF Core database migrations |
| `DependencyInjection.cs` | Registers DbContext, repositories, push provider |

---

### 3.4 API Layer (`HospitalManagement.API`)

**Purpose:** HTTP boundary — receives requests, returns JSON responses.

| Folder | Contents |
|--------|----------|
| `Controllers/` | REST endpoints (thin — delegate to services) |
| `Middleware/` | Exception handling, request logging |
| `Extensions/` | DI registration, JWT, Swagger, DB migration on startup |
| `BackgroundServices/` | Appointment reminder scheduler |
| `Program.cs` | Application entry point |
| `wwwroot/uploads/` | Local lab report file storage |

**Controller rule:** Controllers never contain business logic. They only:
1. Read HTTP input
2. Call a service method
3. Wrap the result in `ApiResponse<T>`

---

## 4. Dependency Injection & Startup

### 4.1 Registration order (`Program.cs`)

```
1. Serilog logging
2. AddInfrastructure()        → DbContext, repositories, push provider
3. AddApplicationServices()   → services, AutoMapper, FluentValidation
4. AddJwtAuthentication()     → JWT bearer + authorization policies
5. AddSwaggerDocumentation()
6. AddControllers()
7. AddHostedService()         → AppointmentReminderBackgroundService
8. AddCors()
```

### 4.2 What gets registered where

**Infrastructure (`DependencyInjection.cs`):**
```
ApplicationDbContext
IGenericRepository<T>       → GenericRepository<T>
IUserRepository             → UserRepository
IDoctorRepository           → DoctorRepository
IPatientRepository          → PatientRepository
IAppointmentRepository      → AppointmentRepository
IPrescriptionRepository     → PrescriptionRepository
ILabReportRepository        → LabReportRepository
IBillingRepository          → BillingRepository
INotificationRepository     → NotificationRepository
IDeviceRegistrationRepository → DeviceRegistrationRepository
IPushNotificationProvider   → LoggingPushNotificationProvider  (stub)
```

**Application (`ServiceCollectionExtensions.cs`):**
```
IAuthService              → AuthService
IDoctorService            → DoctorService
IPatientService           → PatientService
IAppointmentService       → AppointmentService
IPrescriptionService      → PrescriptionService
ILabReportService         → LabReportService
IBillingService           → BillingService
INotificationService      → NotificationService
AutoMapper (MappingProfile)
FluentValidation (all validators in Application assembly)
JwtSettings, NotificationSettings (from appsettings.json)
```

### 4.3 Scoped lifetime

All services and repositories are **Scoped** — one instance per HTTP request. This means:
- A single request shares the same DbContext
- No data leaks between concurrent requests
- DbContext is disposed automatically after the request ends

---

## 5. HTTP Request Pipeline

When a request hits the API, it passes through middleware in this order:

```
Incoming HTTP Request
        │
        ▼
┌─────────────────────┐
│ UseHttpsRedirection │
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ UseStaticFiles      │  ← serves /uploads/lab-reports/...
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ UseRouting          │
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ UseCors             │
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ UseAuthentication   │  ← reads JWT, sets User claims
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ UseAuthorization    │  ← checks [Authorize] roles/policies
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ ExceptionHandling   │  ← catches all unhandled exceptions
│ Middleware          │     returns ApiResponse error JSON
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ RequestLogging      │  ← logs method, path, status, duration
│ Middleware          │
└─────────┬───────────┘
          ▼
┌─────────────────────┐
│ Controller Action   │  ← your endpoint code runs here
└─────────┬───────────┘
          ▼
    JSON Response
```

### Exception mapping

| Exception | HTTP Status |
|-----------|-------------|
| `NotFoundException` | 404 |
| `UnauthorizedAccessException` | 401 |
| `ValidationException` (FluentValidation) | 400 + field errors |
| `BusinessException` | 400 |
| `DuplicateException` | 409 |
| Any other | 500 (generic message, full details logged) |

---

## 6. Standard API Response Format

Every endpoint returns the same wrapper:

```json
{
  "success": true,
  "message": "Success",
  "data": { },
  "errors": null
}
```

**On error:**
```json
{
  "success": false,
  "message": "Validation failed",
  "data": null,
  "errors": ["Email is required", "Password must be at least 6 characters"]
}
```

**Paginated lists** return `PagedResult<T>` inside `data`:

```json
{
  "success": true,
  "data": {
    "items": [ ... ],
    "totalCount": 42,
    "pageNumber": 1,
    "pageSize": 10,
    "totalPages": 5,
    "hasPreviousPage": false,
    "hasNextPage": true
  }
}
```

---

## 7. Authentication & Authorization Flow

### 7.1 Login flow

```mermaid
sequenceDiagram
    participant Client
    participant AuthController
    participant AuthService
    participant UserRepository
    participant PostgreSQL

    Client->>AuthController: POST /api/auth/login {email, password}
    AuthController->>AuthService: LoginAsync(dto)
    AuthService->>UserRepository: GetByEmailAsync(email)
    UserRepository->>PostgreSQL: SELECT * FROM Users WHERE Email = ...
    PostgreSQL-->>UserRepository: User row
    UserRepository-->>AuthService: User entity
    AuthService->>AuthService: BCrypt.Verify(password, hash)
    AuthService->>AuthService: Generate JWT + RefreshToken
    AuthService->>UserRepository: UpdateAsync(user) — save refresh token
    AuthService-->>AuthController: LoginResponseDto
    AuthController-->>Client: ApiResponse { accessToken, refreshToken, user }
```

### 7.2 JWT token contents

When a user logs in, the access token contains these claims:

| Claim | Example |
|-------|---------|
| `userId` | `3fa85f64-5717-4562-b3fc-2c963f66afa6` |
| `email` | `alice@email.com` |
| `role` | `Patient` |
| `fullName` | `Alice Williams` |

### 7.3 Using the token on protected endpoints

```
Authorization: Bearer eyJhbGciOiJIUzI1NiIs...
```

ASP.NET Core reads this in `UseAuthentication`, populates `HttpContext.User`, and `[Authorize]` checks the role.

### 7.4 Authorization policies

| Policy | Allowed Roles |
|--------|---------------|
| `AdminOnly` | Admin |
| `MedicalStaff` | Admin, Doctor, Receptionist |
| `DoctorOnly` | Admin, Doctor |
| `ReceptionistOrAdmin` | Admin, Receptionist |

Controllers use either policies or direct role checks:

```csharp
[Authorize(Policy = "AdminOnly")]
[Authorize(Roles = "Admin,Receptionist,Patient")]
```

### 7.5 "Own resource" access pattern

Some endpoints allow users to access only their own data (e.g., a Patient viewing their appointments). This is enforced in the **service layer**, not just by `[Authorize]`:

```
Controller passes CurrentUserId + CurrentUserRole (from JWT claims)
    → Service checks: does this patient/doctor own this record?
    → throws UnauthorizedAccessException if not
```

---

## 8. Generic Request Flow (CRUD)

This pattern applies to Doctors, Patients, Appointments, Billing, etc.

```mermaid
flowchart TD
    A[HTTP Request] --> B[Controller]
    B --> C{[Authorize] check}
    C -->|Fail| D[401 / 403]
    C -->|Pass| E[FluentValidation]
    E -->|Invalid| F[400 + errors]
    E -->|Valid| G[Service Layer]
    G --> H[Repository Layer]
    H --> I[(PostgreSQL)]
    I --> H
    H --> G
    G --> J[AutoMapper: Entity → DTO]
    J --> K[Controller wraps in ApiResponse]
    K --> L[JSON Response]
```

### Layer responsibilities in one request

| Step | Layer | Example |
|------|-------|---------|
| Receive HTTP | API | `PatientsController.GetAll()` |
| Validate input | Application | `PatientCreateValidator` |
| Business rules | Application | `PatientService.CreateAsync()` — check duplicate email |
| Query database | Infrastructure | `PatientRepository.GetPagedWithSearchAsync()` |
| Map result | Application | `_mapper.Map<PatientResponseDto>(patient)` |
| Return JSON | API | `OkResponse(result)` |

---

## 9. Feature Flows

### 9.1 Book an Appointment (full flow)

```mermaid
sequenceDiagram
    participant Client
    participant AppointmentsController
    participant AppointmentService
    participant DoctorRepository
    participant AppointmentRepository
    participant NotificationService
    participant PushProvider
    participant DB as PostgreSQL

    Client->>AppointmentsController: POST /api/appointments
    AppointmentsController->>AppointmentService: CreateAsync(dto)

    AppointmentService->>DoctorRepository: GetByIdAsync(doctorId)
    AppointmentService->>AppointmentRepository: HasConflictAsync(doctor, date, time)
    Note over AppointmentService: Validates day availability & time slot

    AppointmentService->>AppointmentRepository: GetCountAsync() → generates APT-00001
    AppointmentService->>AppointmentRepository: AddAsync(appointment)
    AppointmentRepository->>DB: INSERT INTO Appointments

    AppointmentService->>NotificationService: NotifyAppointmentEventAsync(Booked)
    NotificationService->>DB: INSERT INTO Notifications (patient + doctor)
    NotificationService->>PushProvider: SendAsync() — logs [PUSH STUB] for now

    AppointmentService-->>AppointmentsController: AppointmentResponseDto
    AppointmentsController-->>Client: ApiResponse { success, data }
```

**Business rules enforced in `AppointmentService`:**
1. Patient and doctor must exist
2. No time-slot conflict for the doctor
3. Appointment day must be in doctor's `AvailableDays`
4. Appointment time must be within `AvailableTimeFrom` – `AvailableTimeTo`
5. Auto-generates `APT-XXXXX` appointment number

---

### 9.2 Appointment status change → notification

```
PATCH /api/appointments/{id}/status  { status: 2 }  (Confirmed)
    │
    ▼
AppointmentService.UpdateStatusAsync()
    ├── Update appointment.Status in DB
    └── NotificationService.NotifyAppointmentEventAsync()
            ├── Status = Confirmed  → NotificationType.AppointmentConfirmed
            ├── Status = Cancelled  → NotificationType.AppointmentCancelled
            └── Status = Completed  → NotificationType.AppointmentCompleted
```

---

### 9.3 Patient registration flow

```
POST /api/patients
    │
    ▼
PatientService.CreateAsync()
    ├── Check email not already registered (DuplicateException)
    ├── Create User entity (Role = Patient, BCrypt password hash)
    ├── Save User via UserRepository
    ├── Generate PatientCode: "PAT-" + (count + 1) zero-padded to 5 digits
    ├── Create Patient entity linked to User
    └── Return PatientResponseDto
```

---

### 9.4 Prescription flow (Doctor only)

```
POST /api/prescriptions  [Authorize: Doctor]
    │
    ▼
PrescriptionService.CreateAsync()
    ├── Resolve doctor from JWT userId → Doctor entity
    ├── Verify appointment belongs to this doctor
    ├── Verify appointment is Confirmed or Completed
    ├── Check no existing prescription for this appointment (1-to-1 rule)
    ├── Create Prescription + PrescriptionItems
    └── Return PrescriptionResponseDto
```

---

### 9.5 Lab report upload flow

```
POST /api/lab-reports  (multipart/form-data)
    │
    ▼
LabReportsController receives IFormFile + LabReportCreateDto
    │
    ▼
LabReportService.CreateAsync()
    ├── Validate patient and doctor exist
    ├── If file provided:
    │     ├── Check size ≤ 10 MB
    │     ├── Check extension: .pdf, .jpg, .jpeg, .png
    │     └── Save to wwwroot/uploads/lab-reports/{patientId}/{guid}.ext
    ├── Create LabReport entity with FilePath, FileOriginalName, FileSizeBytes
    └── Return LabReportResponseDto

File accessible at: GET /uploads/lab-reports/{patientId}/{filename}
(via UseStaticFiles middleware)
```

---

### 9.6 Billing flow

```
POST /api/billing
    │
    ▼
BillingService.CreateAsync()
    ├── Load appointment (must exist)
    ├── Check no existing bill for this appointment (1-to-1 rule)
    ├── Generate BillNumber: "BILL-XXXXX"
    ├── Set fees: ConsultationFee, MedicineFee, LabFee, OtherCharges, Discount
    ├── TotalAmount = computed property (not stored — calculated on read)
    └── Status = Pending

PATCH /api/billing/{id}/payment  { paidAmount, paymentMethod }
    │
    ▼
BillingService.RecordPaymentAsync()
    ├── Add to PaidAmount
    ├── If PaidAmount >= TotalAmount → Status = Paid
    ├── If PaidAmount > 0 but < Total → Status = Partial
    └── Set PaymentDate = UtcNow
```

---

### 9.7 Notification & reminder flow

**In-app notifications (immediate):**
```
AppointmentService (create / update / cancel)
    → NotificationService.NotifyAppointmentEventAsync()
        → Create Notification row in DB (for patient, and doctor if relevant)
        → IPushNotificationProvider.SendAsync()  ← currently logs only
```

**Scheduled reminders (background):**
```mermaid
flowchart LR
    A[AppointmentReminderBackgroundService] -->|every 60 min| B[NotificationService.SendRemindersForDateAsync]
    B --> C[AppointmentRepository.GetAppointmentsForReminderAsync]
    C --> D{Reminder already sent?}
    D -->|No| E[Create AppointmentReminder notification]
    D -->|Yes| F[Skip]
    E --> G[LoggingPushProvider — PUSH STUB log]
```

**Reading notifications (client):**
```
GET  /api/notifications              → paginated list
GET  /api/notifications/unread-count → badge count
PATCH /api/notifications/{id}/read  → mark one read
PATCH /api/notifications/read-all    → mark all read
POST /api/notifications/register-device → store token for future Azure push
```

---

## 10. Database Architecture

### 10.1 Entity relationship overview

```
Users ──1:1── Doctors
  │
  └──1:1── Patients ──1:N── Appointments ──1:1── Prescriptions ──1:N── PrescriptionItems
                  │              │
                  │              ├──1:1── Bills
                  │              │
                  ├──1:N── LabReports
                  └──1:N── Notifications

Users ──1:N── Notifications
Users ──1:N── DeviceRegistrations
```

See `docs/ER_Diagram.md` for the full dbdiagram.io schema.

### 10.2 Soft delete

All entities have `IsDeleted = false` by default. `DeleteAsync()` sets `IsDeleted = true` instead of removing the row.

EF Core global query filter (in `ApplicationDbContext`):
```csharp
modelBuilder.Entity<Patient>().HasQueryFilter(e => !e.IsDeleted);
```

Deleted records are invisible to all queries automatically.

### 10.3 Auto-generated codes

| Entity | Format | Generated in |
|--------|--------|--------------|
| Patient | `PAT-00001` | `PatientService.CreateAsync()` |
| Appointment | `APT-00001` | `AppointmentService.CreateAsync()` |
| Bill | `BILL-00001` | `BillingService.CreateAsync()` |

Pattern: `PREFIX-` + `(current count + 1)` padded to 5 digits.

### 10.4 Migrations

| Migration | Creates |
|-----------|---------|
| `InitialCreate` | All core tables + seed data |
| `AddNotifications` | `Notifications`, `DeviceRegistrations` tables |

Migrations run automatically on startup via `MigrateAndSeedDatabaseAsync()`.

---

## 11. Background Services

### `AppointmentReminderBackgroundService`

| Setting | Default | Location |
|---------|---------|----------|
| `ReminderHoursBefore` | 24 hours | `appsettings.json → NotificationSettings` |
| `BackgroundServiceIntervalMinutes` | 60 minutes | `appsettings.json → NotificationSettings` |

**How it works:**
1. Runs in a loop every N minutes (separate from HTTP requests)
2. Calculates target date: `UtcNow + ReminderHoursBefore`
3. Finds all Scheduled/Confirmed appointments on that date
4. Sends reminder notification if one hasn't been sent yet
5. Creates `Notification` row + calls push provider stub

---

## 12. Cross-Cutting Concerns

### 12.1 Validation (FluentValidation)

Validators run automatically before the controller action executes. Example — `AppointmentCreateValidator`:
- `PatientId` and `DoctorId` required
- `AppointmentDate` must be today or future
- `ReasonForVisit` required, max 500 chars

On failure → `ValidationException` → middleware returns 400 with error list.

### 12.2 Mapping (AutoMapper)

`MappingProfile.cs` defines all Entity → DTO conversions. Example:
```
Doctor entity  →  DoctorResponseDto
  (includes User.FullName, User.Email via ForMember)
```

Services call `_mapper.Map<DoctorResponseDto>(doctor)` — never manually copy properties.

### 12.3 Logging (Serilog)

| Output | Path |
|--------|------|
| Console | stdout (development) |
| File | `logs/hospital-api-YYYYMMDD.log` |

`RequestLoggingMiddleware` logs every request:
```
HTTP GET /api/doctors responded 200 in 45ms
```

### 12.4 Pagination & Search

All list endpoints accept:
```
?pageNumber=1&pageSize=10&search=cardio&sortBy=createdAt&sortOrder=desc
```

`PaginationParams` caps `pageSize` at 50. Repositories apply `Skip/Take` and `Where` clauses.

---

## 13. How to Trace Any Feature

Use this checklist when reading unfamiliar code:

```
1. Find the endpoint    → Controllers/{Module}Controller.cs
2. Find the interface   → Application/Interfaces/I{Module}Service.cs
3. Find the logic       → Application/Services/{Module}Service.cs
4. Find the data access → Infrastructure/Repositories/Implementations/{Module}Repository.cs
5. Find the DB table    → Domain/Entities/{Entity}.cs + Infrastructure/Data/Configurations/
6. Find the DTO shape   → Application/DTOs/{Module}/
7. Find the mapping     → Application/Mappings/MappingProfile.cs
```

### Example trace: "How does doctor search work?"

```
GET /api/doctors?search=cardio&pageNumber=1&pageSize=10
  → DoctorsController.GetAll([FromQuery] PaginationParams pagination)
  → DoctorService.GetAllAsync(pagination)
  → DoctorRepository.GetPagedWithSearchAsync(pagination)
      → query.Where(d => d.Specialization.Contains(search) || d.User.FullName.Contains(search) ...)
      → query.Skip().Take() → PagedResult<Doctor>
  → _mapper.Map<IEnumerable<DoctorResponseDto>>(result.Items)
  → OkResponse(mappedPagedResult)
```

---

## 14. Future Extensions

The architecture is designed so these can be added without restructuring:

| Feature | How to add |
|---------|-----------|
| **Azure Notification Hub** | Create `AzureNotificationHubProvider : IPushNotificationProvider`, register in DI instead of `LoggingPushNotificationProvider` |
| **Azure Blob Storage** | Create `IBlobStorageService`, replace local file save in `LabReportService` |
| **Angular frontend** | Calls same REST API; uses JWT from `/api/auth/login`; registers device via `/api/notifications/register-device` |
| **SignalR real-time** | Add hub in API layer; `NotificationService` calls hub after creating DB notification |
| **Email notifications** | Create `IEmailProvider` interface, call from `NotificationService` alongside push provider |

---

## Quick Reference — All Modules

| Module | Controller | Service | Repository | Key Entity |
|--------|-----------|---------|------------|------------|
| Auth | `AuthController` | `AuthService` | `UserRepository` | `User` |
| Doctors | `DoctorsController` | `DoctorService` | `DoctorRepository` | `Doctor` |
| Patients | `PatientsController` | `PatientService` | `PatientRepository` | `Patient` |
| Appointments | `AppointmentsController` | `AppointmentService` | `AppointmentRepository` | `Appointment` |
| Prescriptions | `PrescriptionsController` | `PrescriptionService` | `PrescriptionRepository` | `Prescription` |
| Lab Reports | `LabReportsController` | `LabReportService` | `LabReportRepository` | `LabReport` |
| Billing | `BillingController` | `BillingService` | `BillingRepository` | `Bill` |
| Notifications | `NotificationsController` | `NotificationService` | `NotificationRepository` | `Notification` |

---

*For endpoint details and request/response samples, see `docs/API_Documentation.md`.*  
*For database schema, see `docs/ER_Diagram.md`.*  
*For setup instructions, see `docs/Deployment.md`.*
