# TenantHub — Project Plan

## Goal

Build a production-grade Multi-Tenant SaaS HR & Project Management platform that
demonstrates senior-level .NET 8 fullstack engineering, deployed on Azure.

---

## Task Breakdown

| Task | Description | Branch | Status |
|---|---|---|---|
| Task 0 | GitHub repo setup — scaffold, .gitignore, README | `feature/task-0-repo-scaffold` | ✅ Done |
| Task 1 | .NET solution + Domain layer | `feature/task-1-domain-layer` | 🔄 In Progress |
| Task 2 | Application layer — CQRS + MediatR | `feature/task-2-application-cqrs` | ⏳ Pending |
| Task 3 | Infrastructure — EF Core + multi-tenant query filters | `feature/task-3-infrastructure-ef` | ⏳ Pending |
| Task 4 | API layer — exception handling + Swagger | `feature/task-4-api-foundation` | ⏳ Pending |
| Task 5 | Azure AD B2C tenant setup | `feature/task-5-b2c-setup` | ⏳ Pending |
| Task 6 | API auth + tenant resolution middleware | `feature/task-6-auth-middleware` | ⏳ Pending |
| Task 7 | Frontend scaffold + B2C authentication | `feature/task-7-frontend-scaffold` | ⏳ Pending |
| Task 8 | Tenant + User API and UI (first end-to-end slice) | `feature/task-8-tenant-user-slice` | ⏳ Pending |
| Task 9 | Projects + Tasks API and UI (core domain slice) | `feature/task-9-projects-tasks` | ⏳ Pending |
| Task 10 | Structured logging, telemetry, observability | `feature/task-10-observability` | ⏳ Pending |
| Task 11 | Azure Bicep IaC + GitHub Actions CI/CD | `feature/task-11-azure-cicd` | ⏳ Pending |

---

## Task 0 — GitHub Repository Setup

**Objective:** Professional repo hygiene from day one.

**Delivered:**
- GitHub repo at `https://github.com/MrHope123/TenantHub`
- `.gitignore` combining VisualStudio + Node templates
- `MIT` LICENSE
- `README.md` with project overview and tech stack
- Folder structure: `src/`, `frontend/`, `infra/`, `tests/`, `.github/workflows/`
- Branch protection on `main` (require PR + approval)
- `develop` as the integration branch

---

## Task 1 — .NET Solution Scaffold and Domain Layer

**Objective:** Create the .NET 8 solution and define all core Domain entities.

**Delivered:**
- `TenantHub.sln` with 4 source projects + 3 test projects
- Dependency rules enforced via project references
- Domain entities: `Tenant`, `User`, `Project`, `ProjectTask`
- Base classes: `BaseEntity`, `AuditableEntity`, `BaseEvent`
- `ITenantEntity` interface — drives EF Core global query filters in Task 3
- Enums: `TenantPlan`, `UserRole`, `ProjectStatus`, `TaskStatus`
- Domain events: `TaskCompletedEvent`
- Domain exceptions: `NotFoundException`, `ForbiddenAccessException`, `DomainException`
- Unit tests: 15 tests covering entity construction, state transitions, events, exceptions

**Key design decisions:**
- Domain has zero NuGet dependencies — no infrastructure coupling possible
- Entities use static factory methods (`Tenant.Create(...)`) instead of public constructors
- `ProjectTask.Complete()` raises `TaskCompletedEvent` as a domain event, not a direct side effect
- EF Core requires a private parameterless constructor on each entity — added alongside the factory method

---

## Task 2 — Application Layer: CQRS with MediatR (Upcoming)

**Objective:** Wire MediatR, implement pipeline behaviours, and build the first CQRS slice.

**Will deliver:**
- `ITenantContext` and `IApplicationDbContext` interfaces
- `LoggingBehaviour` and `ValidationBehaviour` pipeline behaviours
- First CQRS slice: `CreateTenantCommand` + `GetTenantByIdQuery`
- `DependencyInjection.cs` registering MediatR, FluentValidation, AutoMapper
- Validator unit tests and handler tests

---

## Git Workflow

```
main          ← protected, production-ready only (PR required)
└── develop   ← integration branch
    └── feature/task-X-description  ← one branch per task
```

Each task follows:
1. Cut branch from `develop`
2. Build + commit with conventional commit messages
3. Push branch
4. Open PR: `feature/task-X` → `develop`
5. Review + merge
6. Cut next task branch

**Commit message convention:**
```
feat:     new feature
fix:      bug fix
refactor: code change without feature or fix
test:     adding or updating tests
chore:    build scripts, CI, config
docs:     documentation only
```

---

## Architecture Decision Records

| # | Decision | Rationale |
|---|---|---|
| ADR-001 | Shared DB, row-level tenant isolation via EF Core global query filters | Balance between isolation and cost; avoids N databases while keeping per-tenant data invisible across tenants |
| ADR-002 | Dual tenant resolution: JWT claim (priority) + subdomain fallback | JWT is authoritative post-auth; subdomain supports direct API calls and local dev without subdomains |
| ADR-003 | Static factory methods on entities instead of public constructors | Enforces invariants at creation time; EF Core gets a private parameterless constructor |
| ADR-004 | Domain events dispatched post-SaveChanges, not inline | Keeps domain logic pure; side effects (email, notifications) handled in Application layer handlers |
| ADR-005 | LocalDB for local dev, Azure SQL for production | Zero install overhead locally; production parity via EF Core provider swap |
