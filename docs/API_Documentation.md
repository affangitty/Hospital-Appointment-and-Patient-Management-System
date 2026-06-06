# Hospital Management API Documentation

Base URL: `https://localhost:7xxx/api` (see `launchSettings.json` for port)

All responses use the unified wrapper:

```json
{
  "success": true,
  "message": "Success",
  "data": { },
  "errors": null
}
```

## Authentication

### POST `/api/auth/register` (Public)

**Request:**
```json
{
  "fullName": "John Doe",
  "email": "john@email.com",
  "password": "Password@123",
  "phoneNumber": "9876543210",
  "role": 4
}
```

**Response:**
```json
{
  "success": true,
  "message": "Registration successful",
  "data": {
    "accessToken": "eyJhbG...",
    "refreshToken": "base64...",
    "expiresAt": "2026-06-05T11:00:00Z",
    "user": {
      "id": "guid",
      "fullName": "John Doe",
      "email": "john@email.com",
      "role": "Patient",
      "phoneNumber": "9876543210"
    }
  }
}
```

### POST `/api/auth/login` (Public)

**Request:**
```json
{
  "email": "admin@hospital.com",
  "password": "Admin@123"
}
```

### POST `/api/auth/refresh` (Authenticated)

**Request:**
```json
{ "refreshToken": "your-refresh-token" }
```

### GET `/api/auth/me` (Authenticated)

Returns current user profile.

### PUT `/api/auth/change-password` (Authenticated)

**Request:**
```json
{
  "currentPassword": "Admin@123",
  "newPassword": "NewAdmin@456"
}
```

---

## Doctors

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/doctors?pageNumber=1&pageSize=10&search=cardio` | Admin, Receptionist |
| GET | `/api/doctors/{id}` | Admin, Receptionist, Patient |
| GET | `/api/doctors/specializations` | Public |
| GET | `/api/doctors/{id}/availability?date=2026-06-10` | Public |
| POST | `/api/doctors` | Admin |
| PUT | `/api/doctors/{id}` | Admin, Doctor (own) |
| DELETE | `/api/doctors/{id}` | Admin |

**Create Doctor:**
```json
{
  "fullName": "Dr. Jane Doe",
  "email": "jane@hospital.com",
  "password": "Doctor@123",
  "phoneNumber": "9999990010",
  "registrationNumber": "DOC-00004",
  "specialization": "Neurology",
  "department": "Neurology",
  "qualification": "MD, DM",
  "experienceYears": 12,
  "consultationFee": 600,
  "availableDays": "Mon,Wed,Fri",
  "availableTimeFrom": "09:00:00",
  "availableTimeTo": "17:00:00"
}
```

---

## Patients

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/patients?pageNumber=1&pageSize=10&search=alice` | Admin, Receptionist, Doctor |
| GET | `/api/patients/{id}` | Admin, Receptionist, Doctor, Patient (own) |
| GET | `/api/patients/search?q=PAT-00001` | Admin, Receptionist, Doctor |
| POST | `/api/patients` | Admin, Receptionist |
| PUT | `/api/patients/{id}` | Admin, Receptionist, Patient (own) |
| DELETE | `/api/patients/{id}` | Admin |

---

## Appointments

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/appointments?date=2026-06-10&status=1&doctorId=guid` | Admin, Receptionist |
| GET | `/api/appointments/{id}` | Admin, Receptionist, Doctor, Patient (own) |
| GET | `/api/appointments/my` | Patient |
| GET | `/api/appointments/doctor/{doctorId}` | Admin, Receptionist, Doctor |
| POST | `/api/appointments` | Admin, Receptionist, Patient |
| PUT | `/api/appointments/{id}` | Admin, Receptionist |
| PATCH | `/api/appointments/{id}/status` | Admin, Receptionist, Doctor |
| DELETE | `/api/appointments/{id}?reason=Patient%20request` | Admin, Receptionist |

**Book Appointment:**
```json
{
  "patientId": "patient-guid",
  "doctorId": "doctor-guid",
  "appointmentDate": "2026-06-15",
  "appointmentTime": "10:30:00",
  "reasonForVisit": "Chest pain evaluation",
  "notes": "First visit"
}
```

**Update Status:**
```json
{
  "status": 3,
  "cancelledReason": null
}
```

---

## Prescriptions

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/prescriptions/{id}` | Admin, Doctor, Patient (own) |
| GET | `/api/prescriptions/patient/{patientId}` | Admin, Doctor, Patient (own) |
| GET | `/api/prescriptions/appointment/{appointmentId}` | Admin, Doctor, Patient |
| POST | `/api/prescriptions` | Doctor |
| PUT | `/api/prescriptions/{id}` | Doctor (own) |

**Create Prescription:**
```json
{
  "appointmentId": "appointment-guid",
  "diagnosis": "Hypertension Stage 1",
  "notes": "Lifestyle changes recommended",
  "followUpDate": "2026-07-01",
  "items": [
    {
      "medicineName": "Amlodipine",
      "dosage": "5mg",
      "frequency": "Once daily",
      "durationDays": 30,
      "instructions": "Take after breakfast"
    }
  ]
}
```

---

## Lab Reports

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/lab-reports/{id}` | Admin, Doctor, Patient (own) |
| GET | `/api/lab-reports/patient/{patientId}` | Admin, Doctor, Patient (own) |
| POST | `/api/lab-reports` (multipart/form-data) | Admin, Doctor, Receptionist |
| PUT | `/api/lab-reports/{id}` (multipart/form-data) | Admin, Doctor |
| DELETE | `/api/lab-reports/{id}` | Admin |

**Form fields:** `patientId`, `doctorId`, `testName`, `testDate`, `result`, `remarks`, `appointmentId` (optional), `file` (optional, max 10MB, .pdf/.jpg/.png)

---

## Billing

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/billing?status=1&fromDate=2026-06-01&toDate=2026-06-30` | Admin, Receptionist |
| GET | `/api/billing/{id}` | Admin, Receptionist, Patient (own) |
| GET | `/api/billing/patient/{patientId}` | Admin, Receptionist, Patient (own) |
| GET | `/api/billing/appointment/{appointmentId}` | Admin, Receptionist |
| POST | `/api/billing` | Admin, Receptionist |
| PUT | `/api/billing/{id}` | Admin, Receptionist |
| PATCH | `/api/billing/{id}/payment` | Admin, Receptionist |
| GET | `/api/billing/summary` | Admin |

**Generate Bill:**
```json
{
  "appointmentId": "appointment-guid",
  "consultationFee": 500,
  "medicineFee": 200,
  "labFee": 150,
  "otherCharges": 50,
  "discount": 0
}
```

**Record Payment:**
```json
{
  "paidAmount": 900,
  "paymentMethod": "UPI"
}
```

---

## Notifications

| Method | Endpoint | Roles |
|--------|----------|-------|
| GET | `/api/notifications?pageNumber=1&pageSize=10` | Authenticated |
| GET | `/api/notifications/unread-count` | Authenticated |
| PATCH | `/api/notifications/{id}/read` | Authenticated |
| PATCH | `/api/notifications/read-all` | Authenticated |
| POST | `/api/notifications/register-device` | Authenticated |

**Register Device (for future Azure push):**
```json
{
  "platform": "Web",
  "deviceToken": "device-handle-from-client"
}
```

**Notification triggers (automatic):**
- Appointment booked, confirmed, cancelled, completed, rescheduled
- 24-hour reminder via background service

**Push delivery:** Currently uses a logging stub. Replace `IPushNotificationProvider` with Azure Notification Hub when ready.

---

## Seed Data Credentials

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@hospital.com | Admin@123 |
| Receptionist | receptionist@hospital.com | Reception@123 |
| Doctor | dr.smith@hospital.com | Doctor@123 |
| Patient | alice@email.com | Patient@123 |

## Swagger

Interactive API docs available at `/swagger` in Development mode. Use **Authorize** button with `Bearer {token}`.
