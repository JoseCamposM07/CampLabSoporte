# Agent Developer Guide (CampLabSoporte)

This guide provides high-signal context and exact commands to prevent errors during development.

## Architecture & Framework Highlights

- **Target Platform:** ASP.NET Core Razor Pages targeting **.NET 10.0** (`net10.0`).
- **Project Structure:** Single project at the root level (`CampLabSoporte.csproj`). No `.sln` file is present.
  - `/Models/` – EF Core entities (`Usuario` inheriting from `IdentityUser`, `TicketSolicitud`, etc.).
  - `/Pages/` – Razor pages grouped by feature (`Account/`, `Servicios/`, `TicketSolicitud/`).
  - `/Data/` – DbContext and seeding files.
- **Database Backend:** PostgreSQL via Entity Framework Core (`Npgsql.EntityFrameworkCore.PostgreSQL`).
- **Static Assets Delivery:** Uses modern **.NET 10** `app.MapStaticAssets()` and `WithStaticAssets()` in `Program.cs`. Put all static files inside `/wwwroot`.

## Database Config & Git Caveats

- **Connection String:** Specified in `appsettings.Development.json` under `"ConnectionStrings:CampLabConnection"`.
- **Git Ignore:** `appsettings.Development.json` is listed in `.gitignore` to protect local setups, but a template is currently present/tracked. **Do not commit changes to appsettings.Development.json or any local passwords to Git.**
- **Seeding & Default Users:** Handled on startup by `DbInitializer.SeedDataAsync`.
  - Creates roles: `"Administrador"`, `"Técnico"`, `"Cliente"`.
  - Seeds admin user: `admin@camplab.com` with password `JcAdmin_07` (roles: `Técnico`, `Administrador`).

## Developer CLI Commands

### Build & Run
- **Build the project:**
  ```bash
  dotnet build
  ```
- **Run the app with hot-reload:**
  ```bash
  dotnet watch
  ```

### Database & Migrations (EF Core)
Ensure you have the `dotnet-ef` global/local tool installed.
- **Add a new migration:**
  ```bash
  dotnet ef migrations add <MigrationName>
  ```
- **Apply migrations to PostgreSQL database:**
  ```bash
  dotnet ef database update
  ```

## Quality Standards

- **Nullable & Usings:** Both `<Nullable>enable</Nullable>` and `<ImplicitUsings>enable</ImplicitUsings>` are enabled in `CampLabSoporte.csproj`. Make sure code respects nullable reference types and utilizes implicit usings where appropriate.
- **Testing:** No unit test projects currently exist in this repository.
