# Deployment Guide — Hospital Management API

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [PostgreSQL 15+](https://www.postgresql.org/download/)
- Git

---

## Local Development Setup

### 1. Clone / Open Project

```bash
cd "Hospital Management"
```

### 2. Configure PostgreSQL

Create database and user:

```sql
CREATE DATABASE "HospitalManagementDB";
CREATE USER hospital_user WITH PASSWORD 'your_secure_password';
GRANT ALL PRIVILEGES ON DATABASE "HospitalManagementDB" TO hospital_user;
```

### 3. Update Connection String

Edit `src/HospitalManagement.API/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=HospitalManagementDB;Username=postgres;Password=yourpassword"
  }
}
```

### 4. Apply Migrations

```bash
cd src/HospitalManagement.API
dotnet ef database update --project ../HospitalManagement.Infrastructure
```

This applies both `InitialCreate` and `AddNotifications` migrations.

### 5. Run the API

```bash
dotnet run --project src/HospitalManagement.API
```

- Swagger UI: `https://localhost:7xxx/swagger`
- Logs: `src/HospitalManagement.API/logs/hospital-api-*.log`
- File uploads: `src/HospitalManagement.API/wwwroot/uploads/lab-reports/`

### 6. Verify

Login with seed admin account:

```bash
curl -X POST https://localhost:7xxx/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@hospital.com","password":"Admin@123"}'
```

---

## Production Deployment

### 1. Publish Application

```bash
dotnet publish src/HospitalManagement.API -c Release -o ./publish
```

### 2. Environment Variables

Set these in your hosting environment (do **not** commit secrets):


| Variable                               | Description                  |
| -------------------------------------- | ---------------------------- |
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `JwtSettings__Secret`                  | Min 32-char signing key      |
| `JwtSettings__Issuer`                  | Token issuer                 |
| `JwtSettings__Audience`                | Token audience               |
| `ASPNETCORE_ENVIRONMENT`               | `Production`                 |


### 3. Run Migrations (Production)

```bash
cd publish
dotnet HospitalManagement.API.dll
# Migrations run automatically on startup
```

Or run migrations separately:

```bash
dotnet ef database update --project src/HospitalManagement.Infrastructure --startup-project src/HospitalManagement.API
```

---

## Notifications

- In-app notifications are stored in PostgreSQL and available via `/api/notifications`
- Appointment reminders run automatically via `AppointmentReminderBackgroundService` (every 60 minutes by default)
- Push delivery uses a **logging stub** — check API logs for `[PUSH STUB]` entries
- Configure reminder timing in `appsettings.json`:

```json
"NotificationSettings": {
  "ReminderHoursBefore": 24,
  "BackgroundServiceIntervalMinutes": 60
}
```

---

## Project Structure

```
HospitalManagement/
├── src/
│   ├── HospitalManagement.API/          # Web API entry point
│   ├── HospitalManagement.Application/  # Services, DTOs, Validators
│   ├── HospitalManagement.Domain/       # Entities, Enums
│   └── HospitalManagement.Infrastructure/ # EF Core, Repositories
└── docs/
    ├── API_Documentation.md
    ├── Requirements
    └── Deployment.md
```

