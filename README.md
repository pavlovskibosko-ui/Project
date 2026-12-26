# TechManager — Web Application

A student project for **Software Design and Testing**: manual device inventory, software-update history, diagnostics, dashboard and shared user access. **TechManager is now a web application**, built with ASP.NET Core Web API and React.js. The original Windows Forms implementation is preserved separately.

## Original desktop version (legacy)

The [legacy-desktop branch](https://github.com/pavlovskibosko-ui/Project/tree/legacy-desktop) contains the original desktop project, with its own source code, SQL script and installation instructions. The setup below applies only to the current web version.

## Features / functional modules

1. **Authentication** — registration and login (ASP.NET Core Identity, signed JWT; failed-login lockout).
2. **Dashboard** — total, updated and pending devices, latest diagnostic alerts, recent activity.
3. **Devices** — CRUD, manual hardware/OS fields, search, filtering and sorting.
4. **Software updates** — view and append update records; latest dated update can change device status.
5. **Diagnostics** — view and append manual diagnostic records.
6. **Activity log** — recent inventory and access changes, with actor and time; survives deletion of devices.
7. **Users & roles** — Admin can list registered accounts and change another user's role; User has read-only access. A changed role invalidates the user's current JWT session.

The records are entered manually; the app does not scan real hardware or install OS updates. The five example devices are based on the original project, not live device readings.

## Local setup (Windows)

Prerequisites:
- .NET 8 SDK (tested with 8.0.428) and Visual Studio with ASP.NET/web development workload, or the command line.
- SQL Server Express (running as `localhost\SQLEXPRESS`) or another SQL Server instance and permissions to create the new database.
- Node.js 22+ and npm; two PowerShell terminals.

Clone the web migration branch for the current web version:

```powershell
git clone -b web-migration https://github.com/pavlovskibosko-ui/Project.git
cd Project
```

### Terminal 1 — Backend

From the repository root:

```powershell
cd Backend/TechManager.API
dotnet restore
# Generate a random signing key. The actual key never belongs in GitHub.
$key = [Guid]::NewGuid().ToString("N") + [Guid]::NewGuid().ToString("N")
dotnet user-secrets set "Jwt:Key" "$key"
dotnet user-secrets set "Seed:AdminEmail" "admin@example.com"
# Replace the placeholder below with your own strong, unique password.
dotnet user-secrets set "Seed:AdminPassword" "YOUR_OWN_STRONG_PASSWORD"
dotnet run
```

Choose a real local password containing 8+ characters, uppercase, lowercase, a digit and a symbol; the placeholder is not a valid password. On the first run the API creates a dedicated SQL Server database called **TechManagerWeb**, roles, and the sample inventory. No destructive SQL script is needed. Do not run the old desktop database script against the web database. This initial student version uses EF Core `EnsureCreated` to create a fresh database, not a schema migration for the previous desktop DB. If your SQL Server uses another instance, override the connection locally:

```powershell
dotnet user-secrets set "ConnectionStrings:Inventory" "Server=localhost;Database=TechManagerWeb;Integrated Security=True;TrustServerCertificate=True"
```

The default launch profile opens development Swagger at http://localhost:5080/swagger. To log in through Swagger, call POST /api/auth/login, copy the accessToken and use **Authorize** (paste just the token).

### Terminal 2 — Frontend

From the repository root in a separate terminal:

```powershell
cd Frontend
npm ci
npm run dev
```

Open http://localhost:5173 in Edge or Chrome. Sign in with the Admin credentials configured earlier. Create a separate User account via Register and demonstrate the different permissions. Admin email/password are only for bootstrap; the app stores hashed passwords in Identity, and does not reset a preexisting Admin's password each start. Set `Seed:DemoData=false` before first startup for an empty inventory. Default API traffic is proxied by Vite locally; use `VITE_API_BASE` and the allowed CORS origin if running separately.

## Architecture

```text
Backend/
  TechManager.API/              Presentation: controllers, REST, Swagger, auth middleware, ProblemDetails
  TechManager.Application/      Use cases, DTOs, repository and account service interfaces
  TechManager.Domain/           Entities, validation, business rules, activity enum
  TechManager.Infrastructure/   EF Core SQL Server, repository, Identity, JWT and database initialization
  TechManager.UnitTests/        xUnit + Moq, domain and use case tests
  TechManager.IntegrationTests/ xUnit + WebApplicationFactory, actual HTTP API against SQLite in memory
Frontend/
  src/pages/                    Functional modules and device details
  src/components/               Layout, form controls and shared status components
  src/services/                 Typed REST client and centralized API errors
  src/models/                   TypeScript models and validation
  src/hooks/                    Reusable query state/cancellation
  src/context/                  JWT session state and expiry
```

Dependency direction: API → Application/Infrastructure; Infrastructure → Application; Application → Domain; Domain has no dependencies on other layers. Original device models, validators, constants, and DeviceCatalog are reused. ADO.NET and WinForms are replaced by EF Core and React.

## API overview

| Method | Path | Role |
|---|---|---|
| POST | /api/auth/register, /api/auth/login | Anonymous |
| GET | /api/dashboard | User, Admin |
| GET | /api/devices, /api/devices/{id} | User, Admin |
| POST | /api/devices | Admin |
| PUT, DELETE | /api/devices/{id} | Admin |
| GET | /api/updates, /api/diagnostics | User, Admin |
| GET, POST | /api/devices/{id}/updates | Read: User/Admin; Write: Admin |
| GET, POST | /api/devices/{id}/diagnostics | Read: User/Admin; Write: Admin |
| GET | /api/activity | User, Admin |
| GET | /api/users | Admin |
| PUT | /api/users/{id}/role | Admin |

Device query parameters: `search`, `status`, `os`, `sort`, `type`. The history endpoints accept `deviceId`. History is deliberately append-only, and deleting a device also deletes its linked update/diagnostic records but preserves the audit log. The dashboard counts the latest diagnostic result per device.

## Testing

From repository root:

```powershell
dotnet test Backend/TechManager.sln
cd Frontend
npm ci
npm test
npm run build
```

Backend tests exercise original validators and filtering, application service rules with mocked repository, authentication, forbidden access, role changes and session invalidation, CRUD, history, dashboard, audit and validation. API integration uses an isolated relational SQLite database rather than requiring SQL Server. The SQL Server model test generates the actual SQL Server DDL without connecting to a live instance. Frontend tests use Vitest and Testing Library for validation, auth form and status labels. The React build also runs TypeScript checking.

## Scope and security

This is a local, shared-inventory student project, not a multi-tenant or production system. Registered Users read the shared example inventory, including audit information. Admins manage data. Local JWTs are stored in sessionStorage and expire automatically. Never commit your JWT key, admin password, real personal inventory, or database credentials. For a deployed system, configure HTTPS, secret management, restricted account enrollment, abuse protection, migrations and a stricter audit/privacy policy. No Flutter app or commercial-scale deployment is included because a web app was requested.
