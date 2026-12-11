# Clinic Management System - .NET 8 Migration

## Overview
This is a Clinic Management System migrated from ASP.NET Web Forms (.NET 4.5.2) to .NET 8 using clean architecture principles.

## Architecture
The solution follows Clean Architecture with four layers:

```
src/
├── ClinicManagement.Domain/          # Domain entities, interfaces, enums
├── ClinicManagement.Application/     # Business logic, services, DTOs, mappings
├── ClinicManagement.Infrastructure/  # EF Core, repositories, data access
└── ClinicManagement.Web/             # Razor Pages UI, ViewModels

tests/
└── ClinicManagement.UnitTests/       # Unit tests for services
```

## Prerequisites
- .NET 8 SDK
- SQL Server (or SQL Server Express)

## Setup
1. Update the connection string in `src/ClinicManagement.Web/appsettings.json`
2. Run database migrations or use the existing SQL scripts in `Database Files/`
3. Run the application: `dotnet run --project src/ClinicManagement.Web`

## Features
- **Patient Portal**: Registration, appointment booking, treatment history, bills
- **Doctor Portal**: Pending appointments, patient management, billing
- **Admin Portal**: Doctor/staff management, clinic overview

## Migration Notes
- Migrated from ASP.NET Web Forms to Razor Pages
- ADO.NET replaced with Entity Framework Core 8.0
- Session state preserved using ASP.NET Core session
- Web.config replaced with appsettings.json
- Global.asax replaced with Program.cs
- Master pages replaced with _Layout.cshtml

## Build
```bash
dotnet restore ClinicManagement.slnx
dotnet build ClinicManagement.slnx
```
