# TechManager — Web Application

**TechManager is now a web application** developed for the Software Design and Testing course.

The project manages a manual inventory of devices, hardware and operating systems, software updates and diagnostics through a browser.

## Current web version

**[Open the web application source (web-migration branch)](https://github.com/pavlovskibosko-ui/Project/tree/web-migration)**

- Backend: ASP.NET Core Web API (C#), REST API, Clean Architecture
- Frontend: React.js and TypeScript
- Database: Microsoft SQL Server with Entity Framework Core
- Authentication and authorization: JWT, Admin and User roles
- Documentation: Swagger / OpenAPI
- Testing: xUnit, Moq, API integration tests and Vitest frontend tests

### Main modules

1. Registration and login
2. Dashboard
3. Device management — CRUD, search, filtering and sorting
4. Software update history
5. Diagnostics
6. Activity log
7. Users and roles

### Running the web application

Clone the **web-migration** branch:

```powershell
git clone -b web-migration https://github.com/pavlovskibosko-ui/Project.git
```

Follow the [web installation and startup guide](https://github.com/pavlovskibosko-ui/Project/blob/web-migration/README.md) to configure SQL Server and local secrets and start the backend and frontend.

The locally running frontend is available at http://localhost:5173 and Swagger at http://localhost:5080/swagger.

## Original desktop version (legacy)

The original Windows Forms source remains on `main` for reference. The following instructions apply only to that version, not the new web application.

Windows Forms application for keeping a manual inventory of phones, laptops, and tablets: hardware, operating system, software updates, and diagnostics.

The application does not read hardware from the computer. Every value is entered by hand.

### Projects

- `TechManager.Domain` — devices, validation, search, and dashboard counts
- `TechManager.Data` — SQL Server access with parameterized ADO.NET
- `TechManager.UI` — Windows Forms dashboard
- `TechManager.Tests` — MSTest, no database required
- `database/TechManager.sql` — database, tables, and the five demo devices

### Run

1. Install the .NET 8 SDK, SQL Server Express, and SQL Server Management Studio.
2. Open `TechManager.sln` in Visual Studio and set **TechManager.UI** as the startup project.
3. In SSMS, connect to `localhost\SQLEXPRESS` with Windows authentication.
4. Open `database/TechManager.sql` and execute it. Running the script again recreates the demo data.
5. Start the application.

The dashboard opens with five devices: **5** total, **4** Updated, **1** Pending.

Samsung Galaxy A71, HP ProBook 450 G5, Samsung Galaxy A16, Lenovo Laptop, and Galaxy Tab S6 Lite.

Connection string in `TechManager.UI/appsettings.json`:

```text
Server=localhost\SQLEXPRESS;Database=TechManager;Integrated Security=True;TrustServerCertificate=True
```

If SQL Server is the default instance, change the server to `localhost`. If the database cannot be opened, the application explains what to fix and then closes.

### Tests

In Visual Studio, open Test Explorer and run all tests in `TechManager.Tests`.

From a terminal:

```text
dotnet test TechManager.sln
```

### What the application does

- Add, edit, and delete a device. Deleting a device also removes its update and diagnostic history.
- Search by name, and filter by update status and operating system.
- Record processor, RAM, storage, and operating system.
- Keep a software-update history. A new update can set the device to Updated or Pending.
- Keep a diagnostic history with result OK, Warning, or Failed.
