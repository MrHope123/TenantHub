# Git Workflow

## Branch Strategy

```
main          ← protected, production-ready only
└── develop   ← integration branch (all features merge here)
    └── feature/task-0-repo-scaffold
    └── feature/task-1-domain-layer
    └── feature/task-2-application-cqrs
    └── ...
```

## Per-Task Flow

```bash
# 1. Always cut from develop
git checkout develop
git pull
git checkout -b feature/task-X-description

# 2. Work — commit as you go
git add .
git commit -m "feat: add ITenantEntity interface and base classes"

# 3. Push and set upstream tracking
git push -u origin feature/task-X-description

# 4. Open PR on GitHub: feature/task-X → develop
# 5. Review + merge
# 6. Delete feature branch after merge
```

## Commit Message Convention

Format: `<type>: <short description>`

| Type | When to use |
|---|---|
| `feat` | New feature or capability |
| `fix` | Bug fix |
| `refactor` | Code change without feature or fix |
| `test` | Adding or updating tests |
| `chore` | Build scripts, CI config, tooling |
| `docs` | Documentation only |

**Examples:**
```
feat: add ITenantEntity interface and HasQueryFilter to DbContext
feat: add TenantResolutionMiddleware with subdomain + JWT strategies
test: add tenant isolation integration test using Testcontainers
chore: add GitHub Actions CI workflow
docs: add Azure B2C setup guide
```

## Branch Protection Rules (main)

- Require pull request before merging
- Require 1 approval
- No direct pushes to main

## Milestone PRs

After every major milestone, open a PR from `develop` → `main`:

| Milestone | After task |
|---|---|
| First stable fullstack release | Task 10 |
| Production deployment | Task 11 |
