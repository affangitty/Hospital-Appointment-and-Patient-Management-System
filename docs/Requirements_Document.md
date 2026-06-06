# Hospital Appointment & Patient Management System

## Requirements Document

**Technology Stack:** ASP.NET Core 8 Web API, PostgreSQL 15, Entity Framework Core

---

## 1. Introduction

### 1.1 Purpose

This document defines functional and non-functional requirements for an enterprise-grade Hospital Appointment & Patient Management System backend API.

### 1.2 Scope

The system supports hospital operations including doctor management, patient registration, appointment booking, prescriptions, lab reports, billing, and appointment notifications. Angular frontend and Azure integrations are planned for future phases.

### 1.3 Intended Users


| Role         | Description                                                   |
| ------------ | ------------------------------------------------------------- |
| Admin        | Full system access, user/doctor management, revenue reports   |
| Doctor       | View appointments, create prescriptions, view patient records |
| Receptionist | Register patients, book/manage appointments, billing          |
| Patient      | Book appointments, view own records, prescriptions, bills     |


---

## 2. Functional Requirements

### 2.1 Authentication & Authorization


| ID         | Requirement                                                    | Priority |
| ---------- | -------------------------------------------------------------- | -------- |
| FR-AUTH-01 | Users shall register with email, password, and role            | High     |
| FR-AUTH-02 | Users shall login and receive JWT access token (60 min)        | High     |
| FR-AUTH-03 | System shall support refresh tokens (7 days)                   | High     |
| FR-AUTH-04 | Users shall change their password when authenticated           | Medium   |
| FR-AUTH-05 | API shall enforce role-based access on all protected endpoints | High     |


### 2.2 Doctor Management


| ID        | Requirement                                                | Priority |
| --------- | ---------------------------------------------------------- | -------- |
| FR-DOC-01 | Admin shall create doctor profiles linked to user accounts | High     |
| FR-DOC-02 | System shall list doctors with search and pagination       | High     |
| FR-DOC-03 | System shall expose doctor availability by date            | High     |
| FR-DOC-04 | Admin shall soft-delete doctors                            | Medium   |


### 2.3 Patient Registration


| ID        | Requirement                                                                | Priority |
| --------- | -------------------------------------------------------------------------- | -------- |
| FR-PAT-01 | Staff shall register patients with auto-generated patient code (PAT-XXXXX) | High     |
| FR-PAT-02 | System shall search patients by name, code, or phone                       | High     |
| FR-PAT-03 | Patients shall update their own profile                                    | Medium   |


### 2.4 Appointment Booking


| ID        | Requirement                                                                                | Priority |
| --------- | ------------------------------------------------------------------------------------------ | -------- |
| FR-APT-01 | Users shall book appointments with conflict detection                                      | High     |
| FR-APT-02 | System shall validate doctor availability (day and time)                                   | High     |
| FR-APT-03 | Appointments shall have auto-generated numbers (APT-XXXXX)                                 | High     |
| FR-APT-04 | Staff shall update appointment status (Scheduled, Confirmed, Completed, Cancelled, NoShow) | High     |
| FR-APT-05 | Patients shall view their own appointments                                                 | High     |


### 2.5 Prescription Management


| ID        | Requirement                                         | Priority |
| --------- | --------------------------------------------------- | -------- |
| FR-PRE-01 | Doctors shall create prescriptions for appointments | High     |
| FR-PRE-02 | Prescriptions shall include multiple medicine items | High     |
| FR-PRE-03 | One prescription per appointment (1-to-1)           | High     |


### 2.6 Lab Reports


| ID        | Requirement                                                                    | Priority |
| --------- | ------------------------------------------------------------------------------ | -------- |
| FR-LAB-01 | Staff shall upload lab reports with optional file (.pdf, .jpg, .png, max 10MB) | High     |
| FR-LAB-02 | Reports shall be stored locally under wwwroot/uploads                          | High     |
| FR-LAB-03 | Patients shall view their own lab reports                                      | High     |


### 2.7 Billing


| ID        | Requirement                                                                 | Priority |
| --------- | --------------------------------------------------------------------------- | -------- |
| FR-BIL-01 | Staff shall generate bills per appointment (BILL-XXXXX)                     | High     |
| FR-BIL-02 | Bills shall compute total: consultation + medicine + lab + other - discount | High     |
| FR-BIL-03 | Staff shall record partial or full payments                                 | High     |
| FR-BIL-04 | Admin shall view revenue summary                                            | Medium   |


### 2.8 Notifications 


| ID        | Requirement                                                                            | Priority |
| --------- | -------------------------------------------------------------------------------------- | -------- |
| FR-NOT-01 | System shall store in-app notifications in PostgreSQL                                  | High     |
| FR-NOT-02 | Notifications shall trigger on appointment book, confirm, cancel, complete, reschedule | High     |
| FR-NOT-03 | Background service shall send 24-hour appointment reminders                            | High     |
| FR-NOT-04 | Users shall register device tokens for future push delivery                            | Medium   |
| FR-NOT-05 | Push provider shall be abstracted (logging stub until Azure NH)                        | High     |


---

## 3. Non-Functional Requirements


| ID     | Requirement                                                         |
| ------ | ------------------------------------------------------------------- |
| NFR-01 | Architecture: Layered (API → Application → Infrastructure → Domain) |
| NFR-02 | Database: PostgreSQL 15 with EF Core migrations                     |
| NFR-03 | All list endpoints support pagination, search, and sorting          |
| NFR-04 | Soft delete on all entities                                         |
| NFR-05 | Unified API response wrapper (`ApiResponse<T>`)                     |
| NFR-06 | Input validation via FluentValidation                               |
| NFR-07 | Structured logging via Serilog (console + rolling file)             |
| NFR-08 | API documentation via Swagger with JWT support                      |
| NFR-09 | Async/await throughout, no synchronous DB calls                     |


---

## 4. System Modules

```
┌─────────────┐   ┌─────────────┐   ┌──────────────┐
│    Auth     │   │   Doctors   │   │   Patients   │
└─────────────┘   └─────────────┘   └──────────────┘
┌─────────────┐   ┌─────────────┐   ┌──────────────┐
│ Appointments│   │Prescriptions│   │  Lab Reports │
└─────────────┘   └─────────────┘   └──────────────┘
┌─────────────┐   ┌─────────────┐
│   Billing   │   │Notifications│
└─────────────┘   └─────────────┘
```

---

## 5. Out of Scope (Current Phase)

- Angular frontend
- Azure Blob Storage (local file storage used)
- Azure Key Vault
- Azure Notification Hub (stub provider in place)
- Email/SMS notifications

---

## 6. Assumptions & Constraints

- Single hospital deployment
- PostgreSQL accessible on localhost or configured host
- JWT secret configured via appsettings (production: environment variables)
- All timestamps stored in UTC