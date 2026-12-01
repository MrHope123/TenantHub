# TenantHub

A production-grade **Multi-Tenant SaaS HR & Project Management Platform** built with .NET 8 and React + TypeScript, deployed on Azure.

## What it demonstrates

- **Multi-Tenancy** — Subdomain + JWT claim dual resolution; EF Core global query filters enforce per-tenant data isolation
- **Clean Architecture** — Domain → Application → Infrastructure → API with strict dependency rules
- **CQRS** — Every use case is a MediatR command or query with FluentValidation pipeline behaviours
- **Azure AD B2C** — External identity, role-based authorization (SuperAdmin, TenantAdmin, Employee)
- **React + TypeScript** — Vite, React Query, MSAL-React, Tailwind CSS; feature-based folder structure
- **Observability** — Serilog structured logging, OpenTelemetry tracing, Application Insights
- **IaC + CI/CD** — Bicep modules for all Azure resources; GitHub Actions for build, test, and deploy

## Architecture

```
TenantHub/
├── src/
│   ├── TenantHub.Domain/          # Entities, interfaces, domain exceptions
│   ├── TenantHub.Application/     # CQRS handlers, validators, pipeline behaviours
│   ├── TenantHub.Infrastructure/  # EF Core, Azure services, identity
│   └── TenantHub.API/             # Controllers, middleware, Program.cs
├── frontend/
│   └── tenanthub-web/             # React 18 + TypeScript + Vite
├── infra/
│   ├── main.bicep
│   └── modules/                   # Per-resource Bicep modules
├── tests/
│   ├── TenantHub.Domain.UnitTests/
│   ├── TenantHub.Application.UnitTests/
│   └── TenantHub.API.IntegrationTests/
└── .github/workflows/             # CI and CD pipelines
```

## Tech Stack

| Layer | Technology |
|---|---|
| Backend | .NET 8, ASP.NET Core, EF Core 8, MediatR, FluentValidation |
| Database (local) | SQL Server LocalDB |
| Database (Azure) | Azure SQL |
| Auth | Azure AD B2C + Microsoft.Identity.Web |
| Frontend | React 18, TypeScript, Vite, React Query, MSAL-React, Tailwind CSS |
| Observability | Serilog, Application Insights, OpenTelemetry |
| IaC | Bicep |
| CI/CD | GitHub Actions |

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js 20+](https://nodejs.org/)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/)
- SQL Server LocalDB (ships with Visual Studio)

### Backend

```bash
cd src
dotnet restore TenantHub.sln
dotnet ef database update --project TenantHub.Infrastructure --startup-project TenantHub.API
dotnet run --project TenantHub.API
```

API runs at `https://localhost:7001` — Swagger at `https://localhost:7001/swagger`

### Frontend

```bash
cd frontend/tenanthub-web
npm install
npm run dev
```

Frontend runs at `http://localhost:5173`

### Running tests

```bash
dotnet test src/TenantHub.sln
```

## Multi-Tenancy Model

Each company registers as a **tenant** with a unique slug (e.g. `acme`).

- Local dev: tenant resolved from `X-Tenant-Slug` header or JWT `tenant_id` claim
- Production: `acme.tenanthub.com` resolves slug from subdomain, then JWT carries the claim

## Deployment

See [`infra/`](./infra/README.md) for Bicep IaC setup and [`docs/azure-b2c-setup.md`](./docs/azure-b2c-setup.md) for Azure AD B2C configuration.

## License

MIT
