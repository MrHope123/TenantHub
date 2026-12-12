# TenantHub — Architecture

## Overview

TenantHub is a Multi-Tenant SaaS platform where multiple companies (tenants) share
one deployed application but their data is completely isolated from each other.

---

## Clean Architecture

Dependencies flow strictly inward. Outer layers know about inner layers, never the reverse.

```
┌─────────────────────────────────────┐
│              TenantHub.API           │  ← HTTP, Controllers, Middleware
│         (Composition Root)           │
├─────────────────────────────────────┤
│        TenantHub.Infrastructure      │  ← EF Core, Azure services, Identity
├─────────────────────────────────────┤
│         TenantHub.Application        │  ← CQRS Handlers, Validators, DTOs
├─────────────────────────────────────┤
│           TenantHub.Domain           │  ← Entities, Enums, Events, Exceptions
│       (zero external dependencies)   │
└─────────────────────────────────────┘
```

| Layer | Responsibility | Depends On |
|---|---|---|
| Domain | Business entities, rules, events | Nothing |
| Application | Use cases via CQRS (MediatR) | Domain |
| Infrastructure | EF Core, Azure, external services | Application |
| API | HTTP interface, middleware, DI wiring | Application + Infrastructure |

---

## Multi-Tenancy Model

Each company registers as a **tenant** with a unique slug (e.g. `acme`).

### Tenant Resolution — Dual Strategy

Every request resolves a tenant before reaching any business logic:

```
Incoming Request
       │
       ▼
UseAuthentication()         ← JWT validated, User.Claims populated
       │
       ▼
TenantResolutionMiddleware
       │
       ├─ Strategy 1: JWT claim  → reads tenant_id from Bearer token (priority)
       │
       └─ Strategy 2: Subdomain  → extracts slug from acme.tenanthub.com
       │
       ▼
DB lookup: slug → TenantId
       │
       ├─ Found  → TenantContext.SetTenant(id, slug)  → request continues
       │
       └─ Not found → 404 Tenant not found
```

### Data Isolation — EF Core Global Query Filters

Every entity implementing `ITenantEntity` gets this filter applied automatically:

```csharp
builder.HasQueryFilter(e => e.TenantId == _tenantContext.TenantId);
```

This means every LINQ query is silently scoped to the current tenant.
No handler ever needs to manually add `.Where(x => x.TenantId == ...)`.

To bypass (admin use only):
```csharp
dbContext.Tenants.IgnoreQueryFilters().ToListAsync();
```

---

## Domain Model

```
Tenant (1) ──────────────── (N) User
   │                               │
   │                               │ AssignedTo
   │                               │
   └──── (N) Project ──── (N) ProjectTask
```

| Entity | Key fields | Tenant-scoped |
|---|---|---|
| Tenant | Id, Name, Slug, Plan, IsActive | No (it IS the tenant) |
| User | Id, TenantId, Email, Role, B2CObjectId | Yes |
| Project | Id, TenantId, Name, Status, Deadline | Yes |
| ProjectTask | Id, TenantId, ProjectId, AssignedToUserId, Status | Yes |

---

## CQRS Pattern

Every use case is a MediatR Command or Query.

```
Controller
    │
    └─ _mediator.Send(new CreateProjectCommand(...))
              │
              ▼
    MediatR Pipeline
              │
              ├─ LoggingBehaviour       ← logs request name + duration
              ├─ ValidationBehaviour    ← runs FluentValidation, throws on failure
              │
              ▼
    CreateProjectCommandHandler
              │
              └─ calls IApplicationDbContext, returns ProjectDto
```

**Commands** — change state (Create, Update, Delete, Assign, Complete)
**Queries** — read state (Get, List, Search) — never modify data

---

## Role-Based Authorization

| Role | Scope | Permissions |
|---|---|---|
| SuperAdmin | Platform | Access all tenants, platform management |
| TenantAdmin | One tenant | Manage users, projects, settings |
| Employee | One tenant | Create/work on tasks within assigned projects |

Roles are stored in the User entity and emitted as a claim in the JWT by Azure AD B2C.

---

## Technology Stack

| Concern | Technology |
|---|---|
| Backend framework | ASP.NET Core 8 Web API |
| ORM | EF Core 8 with SQL Server |
| CQRS / Mediator | MediatR 12 |
| Validation | FluentValidation 11 |
| Object mapping | AutoMapper 13 |
| Authentication | Azure AD B2C + Microsoft.Identity.Web |
| Logging | Serilog + Application Insights sink |
| Tracing | OpenTelemetry + Azure Monitor |
| Frontend | React 18 + TypeScript + Vite |
| State management | React Query (TanStack Query v5) |
| Auth (frontend) | MSAL-React (Azure AD B2C) |
| Styling | Tailwind CSS |
| IaC | Azure Bicep |
| CI/CD | GitHub Actions |
| Database (local) | SQL Server LocalDB |
| Database (Azure) | Azure SQL |
| Secrets | Azure Key Vault + Managed Identity |
