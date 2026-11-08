# Clinic API

REST API for a medical clinic: doctors, patients, appointments, medical records,
prescriptions and payments. Built with ASP.NET Core 8 on top of an existing clinic system,
rewritten from a desktop application into a stateless HTTP API.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-Web%20API-512BD4)
![SQL Server](https://img.shields.io/badge/SQL%20Server-ADO.NET-CC2927?logo=microsoftsqlserver&logoColor=white)
![JWT](https://img.shields.io/badge/Auth-JWT%20%2B%20refresh-000000?logo=jsonwebtokens&logoColor=white)

## Contents

- [What this project does](#what-this-project-does)
- [Access control model](#access-control-model)
- [Endpoints](#endpoints)
- [Architecture](#architecture)
- [Hardening](#hardening)
- [Getting started](#getting-started)
- [Known limitations](#known-limitations)

## What this project does

A clinic runs on shared records: one person can be a patient, a doctor is also a person, an
appointment links both to a medical record and to a payment. The API exposes that model over
HTTP so a web or mobile client can work with it, instead of the WinForms client it came from.

The original logic was not thrown away: the business rules and SQL from the desktop version
were kept and re-used behind controllers, which is why the domain classes still look like
`clsAppointment` / `clsDoctor` rather than EF entities.

## Access control model

Three roles - **Admin**, **Doctor**, **Patient** - carried as JWT role claims. Authentication
issues a 30-minute access token and a 7-day refresh token.

Role checks alone are not enough for medical data, so the API also verifies **ownership**:

| Requirement | Rule |
| --- | --- |
| `DoctorOwnerOrAdmin` | Admins pass; a doctor passes only if `doctorId` belongs to the logged-in user (resolved through the person record) |
| `PatientOwnerOrAdmin` | Admins pass; a patient passes only if `patientId` matches their own record |

Controllers call `IAuthorizationService.AuthorizeAsync(user, resourceId, policy)` with the id
from the request and return `403` when the handler does not succeed. This means a doctor cannot
read another doctor's appointments by simply guessing an id, which is the realistic attack on an
API like this one.

## Endpoints

| Route | Purpose |
| --- | --- |
| `api/Auth` | Login, refresh, logout |
| `api/People` | Person records shared by patients and doctors |
| `api/Patients` | Patient profiles |
| `api/Doctor` | Doctor profiles |
| `api/Appointments` | Book, reschedule, cancel appointments (with ownership checks) |
| `api/AppointmentsStats` | Appointment status statistics |
| `api/MedicalRecord` | Examinations, diagnoses, treatment notes |
| `api/Prescriptions` | Prescriptions with dosage instructions |
| `api/Payment` | Invoices and payment tracking |
| `api/Users` | User accounts and roles |
| `api/Countries` | Country reference data |

Every action is documented with `[ProducesResponseType]`, so Swagger shows the real status codes
(`200`, `201`, `400`, `403`, `404`) instead of a generic contract.

## Architecture

```
Clinic_Api_Project     controllers, DTOs, auth handlers, rate limiting, Swagger
        |
        v
Clinic_BuisnessLayer   entity classes with validation and Save/Find methods
        |
        v
Clinic_DataAccessLayer ADO.NET: parameterized SqlCommand, SqlDataReader, DataTable
        |
        v
SQL Server (Clinic_DB)
```

Deliberate choices:

- **No ORM.** Data access is explicit ADO.NET (`Microsoft.Data.SqlClient`) with parameterized
  queries, which keeps the SQL visible and makes the stored queries easy to review.
- **DTOs at the boundary.** Request DTOs live in `Requests/`, response DTOs are separate, so the
  wire contract does not leak database column names or navigation objects.
- **One class per table** in the data layer, one entity per concept in the business layer.

## Hardening

- **BCrypt** password hashing - no plain-text passwords.
- **Rate limiting** on authentication: 5 attempts per minute per IP, then `429`.
- **Global error handling** middleware that never returns a raw exception to the client.
- **Error logging** to the Windows event log through a dedicated `clsErrorEventLog` helper.
- **CORS policy** configured explicitly rather than `AllowAnyOrigin`.

## Getting started

Prerequisites: .NET 8 SDK, SQL Server, and a database named `Clinic_DB`.

```bash
git clone https://github.com/alimou1sa/Clinic_Api.git
cd Clinic_Api
dotnet run --project Clinic_Api_Project
```

Then open `https://localhost:<port>/swagger`.

Before running, set your connection string in
`Clinic_DataAccessLayer/clsDataAccessSettings.cs`:

```csharp
public static string ConnectionString =
    "Server=.;Database=Clinic_DB;User Id=sa;Password=YOUR_PASSWORD;Encrypt=False;TrustServerCertificate=True;";
```

Log in through `api/Auth/login` first, then click **Authorize** in Swagger and paste the access
token to call the protected endpoints.

## Known limitations

- The database schema is not in the repository yet; the API expects an existing `Clinic_DB`.
- The JWT signing key is hard-coded in `Program.cs` and must move to configuration.
- There are no automated tests for this API yet - the next step is integration tests around the
  ownership policies, since that is where the interesting bugs live.
