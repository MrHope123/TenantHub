# Local Development Setup

## Prerequisites

| Tool | Version | Download |
|---|---|---|
| .NET SDK | 8.0+ | https://dotnet.microsoft.com/download/dotnet/8.0 |
| Node.js | 20+ | https://nodejs.org |
| Visual Studio 2022 | 17.8+ | https://visualstudio.microsoft.com (includes LocalDB) |
| Git | Latest | https://git-scm.com |

> SQL Server LocalDB ships with Visual Studio. No separate SQL Server install needed.

---

## Backend Setup

```bash
# 1. Clone the repo
git clone https://github.com/MrHope123/TenantHub.git
cd TenantHub

# 2. Restore packages
cd src
dotnet restore TenantHub.sln

# 3. Apply database migrations (after Task 3 is complete)
dotnet ef database update \
  --project TenantHub.Infrastructure \
  --startup-project TenantHub.API

# 4. Run the API
dotnet run --project TenantHub.API
```

API runs at: `https://localhost:7001`
Swagger UI: `https://localhost:7001/swagger`
Health check: `https://localhost:7001/health`

---

## Frontend Setup

```bash
# From repo root
cd frontend/tenanthub-web

npm install
npm run dev
```

Frontend runs at: `http://localhost:5173`

The Vite dev server proxies `/api` requests to `https://localhost:7001`.

---

## Running Tests

```bash
# All tests
dotnet test src/TenantHub.sln

# Specific project
dotnet test tests/TenantHub.Domain.UnitTests

# With coverage
dotnet test src/TenantHub.sln --collect:"XPlat Code Coverage"
```

---

## Environment Configuration

**Backend** — `src/TenantHub.API/appsettings.Development.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=TenantHubDev;Trusted_Connection=True"
  },
  "AzureAdB2C": {
    "Instance": "https://tenanthubdev.b2clogin.com",
    "Domain": "tenanthubdev.onmicrosoft.com",
    "TenantId": "<B2C-DIRECTORY-TENANT-ID>",
    "ClientId": "<API-CLIENT-ID>",
    "SignUpSignInPolicyId": "B2C_1_signupsignin"
  }
}
```

**Secrets** — stored in .NET User Secrets (never committed):
```bash
cd src/TenantHub.API
dotnet user-secrets set "AzureAdB2C:ClientSecret" "<value>"
```

**Frontend** — `frontend/tenanthub-web/.env.local`:
```
VITE_B2C_CLIENT_ID=<tenanthub-spa-client-id>
VITE_B2C_AUTHORITY=https://tenanthubdev.b2clogin.com/tenanthubdev.onmicrosoft.com/B2C_1_signupsignin
VITE_B2C_REDIRECT_URI=http://localhost:5173/auth/callback
VITE_API_BASE_URL=http://localhost:5173/api
```

> `.env.local` is in `.gitignore` — never commit it.
> See `.env.example` for the template.

---

## Useful Commands

```bash
# Add a new EF Core migration
dotnet ef migrations add <MigrationName> \
  --project src/TenantHub.Infrastructure \
  --startup-project src/TenantHub.API

# Remove last migration
dotnet ef migrations remove \
  --project src/TenantHub.Infrastructure \
  --startup-project src/TenantHub.API

# Check solution builds clean
dotnet build src/TenantHub.sln --no-restore

# Frontend type check
cd frontend/tenanthub-web
npm run type-check
```
