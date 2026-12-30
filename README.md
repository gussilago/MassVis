# MassVis

**IK209G – Systemutvecklingsprojekt | Initial development skeleton**

MassVis is a proposed municipal material management and traceability system. This repository is a local development baseline, not a production application or a completed SUP deliverable. All demonstration content is synthetic.

## Run locally

Requirements: .NET 10 SDK and a browser. From the repository directory:

```powershell
dotnet restore MassVis.sln
dotnet build MassVis.sln
dotnet run --project MassVis.Web
```

Open http://127.0.0.1:5187/ and choose a preview role. To exercise the business-layer smoke checks:

```powershell
dotnet run --project MassVis.Tests
```

The role selector is deliberately **not municipal authentication**. The application refuses to start outside Development and rejects non-loopback HTTP connections. Do not deploy the preview. No database or external service is configured, and no secret or municipal operational data belongs here.

## Solution

- **MassVis.Web** – ASP.NET Core MVC, shared responsive Swedish UI, fixed routes, preview authentication and authorization.
- **MassVis.Business** – service contracts, role boundaries, configurable features, audit and planned validation.
- **MassVis.Data** – preliminary domain entities and data access contracts; memory-only preview repositories.
- **MassVis.Calculations** – F# class library, calculation boundaries only. Functions intentionally throw until implemented.
- **MassVis.Tests** – basic executable checks of the preview business rules, without additional test packages.

See [Architecture](docs/Architecture.md), [Domain model](docs/DomainModel.md), [Access and audit](docs/AccessAndAudit.md), [Development plan](docs/DevelopmentPlan.md), and [Verification](docs/Verification.md).

## Scope

**Working preview foundation**: role switching; route authorization; enabling and disabling prepared features and measurement methods; configuring the future measurement requirement; adding material types to a temporary register; recording preview page views and configuration changes; audit searching.

**Prepared but not implemented**: operational persistence, transport registration, actual measurement acquisition, approval, sampling, traceability, calculations, editable zone geometry, reporting/PDF, integrations and municipal authentication. Operational forms and pages are clearly marked previews, not live operations.
