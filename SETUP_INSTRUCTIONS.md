# Setup Instructions — Technical Leadership Challenge

Step-by-step commands to push this repo to GitHub and open both PRs.

---

## Prerequisites

- `git` installed and configured
- GitHub CLI: `gh auth login` already done (or run it now)
- .NET 10 SDK installed

---

## Step 1 — Create a new GitHub repository

```bash
cd "c:\Learnings\2026 Bistec Traning\SSE -Track\Month 5 Technical-leadership\CustomerAPI"

gh repo create technical-leadership-challenge-customer-api \
  --public \
  --description "Technical Leadership Challenge — Customer REST API (Clean Architecture .NET 10)" \
  --source . \
  --remote origin
```

> On Windows PowerShell, replace the line continuation `\` with a backtick `` ` ``:
> ```powershell
> gh repo create technical-leadership-challenge-customer-api `
>   --public `
>   --description "Technical Leadership Challenge — Customer REST API (Clean Architecture .NET 10)" `
>   --source . `
>   --remote origin
> ```

---

## Step 2 — Push all branches

```bash
git push origin main
git push origin feature/junior-customer-registration
git push origin fix/mid-level-query-optimization
```

---

## Step 3 — Open PR #1 — Junior Developer Feature

```bash
gh pr create \
  --base main \
  --head feature/junior-customer-registration \
  --title "feat: add customer registration endpoint" \
  --body "$(cat <<'EOF'
## Summary

Adds a new `POST /api/registration/register` endpoint for customer registration.

## Changes
- Added `CustomerRegistration` entity
- Added `RegistrationController` with register, list, delete, and email-check endpoints
- Added `RegistrationHelper` utility service
- Updated `AppDbContext` to include `CustomerRegistrations` table

## Reviewer Notes

This PR was authored by a junior developer. Please review for correctness,
architecture alignment, and best practices. Leave inline comments where improvements
are needed — this PR is used as a teaching exercise.

EOF
)"
```

PowerShell version:
```powershell
gh pr create `
  --base main `
  --head feature/junior-customer-registration `
  --title "feat: add customer registration endpoint" `
  --body "Adds POST /api/registration/register. Junior dev implementation — review for architecture, security, and best practices."
```

---

## Step 4 — Open PR #2 — Mid-Level Query Optimization

```bash
gh pr create \
  --base main \
  --head fix/mid-level-query-optimization \
  --title "perf: add pagination to customer list endpoint" \
  --body "$(cat <<'EOF'
## Summary

Optimizes the customer list query by adding database-level pagination.

## Changes
- Added `PagedResult<T>` DTO
- Added `GetPagedAsync` to `ICustomerRepository` and `CustomerRepository`
- Added `CustomerQueryService` with a builder-style query API
- Exposed `GET /api/customers/paged?pageNumber=1&pageSize=10`

## Reviewer Notes

This PR was authored by a mid-level developer. The approach is mostly sound
but contains one performance pattern used incorrectly and a missing edge-case
guard. Leave comments where you spot the issues.

EOF
)"
```

PowerShell version:
```powershell
gh pr create `
  --base main `
  --head fix/mid-level-query-optimization `
  --title "perf: add pagination to customer list endpoint" `
  --body "Adds GET /api/customers/paged with PagedResult<T>. Mid-level dev optimization — review for correctness and performance."
```

---

## Step 5 — Verify the PRs are live

```bash
gh pr list
```

---

## Step 6 — Run the app locally (main branch)

```bash
git checkout main
dotnet restore
dotnet run
```

Open in browser:
- Scalar API UI: `https://localhost:PORT/scalar/v1`
- OpenAPI JSON:  `https://localhost:PORT/openapi/v1.json`

The port is printed in the terminal output after `dotnet run`.

---

## Quick Reference — What to look for in code review

### PR #1 — Junior (`feature/junior-customer-registration`)

| File | Issue |
|---|---|
| `RegistrationController.cs` | Direct `AppDbContext` injection (bypasses repository) |
| `RegistrationController.cs` | `Console.WriteLine` + `LogInformation` logging plaintext password |
| `RegistrationController.cs` | `DateTime.Now` (local time) instead of `DateTime.UtcNow` |
| `RegistrationController.cs` | `Random().Next()` for ID — should be `Guid.NewGuid()` |
| `RegistrationController.cs` | 400 Bad Request for a conflict (should be 409) |
| `RegistrationController.cs` | `GET /check/{email}` leaks user data — enumeration attack |
| `RegistrationController.cs` | `CustomerRegisterRequest` class defined in controller file |
| `RegistrationController.cs` | `getAllRegistrations()` returns entity directly, exposes `Password` |
| `CustomerRegistration.cs` | Plaintext `Password` field on domain entity |
| `CustomerRegistration.cs` | Mixed naming: `first_name`, `ID`, `Email` — inconsistent |
| `RegistrationHelper.cs` | `static AppDbContext` field — not thread-safe, bypasses DI |
| `RegistrationHelper.cs` | `IsStrongPassword` allows 3-char passwords |
| `Program.cs` | `AddScoped<RegistrationController>()` — unnecessary manual registration |
| `Program.cs` | `AddDbContext` registered twice with different DB names and Singleton lifetime |
| All files | No unit tests, no CancellationToken, no consistent error shape |

### PR #2 — Mid-Level (`fix/mid-level-query-optimization`)

| File | Issue |
|---|---|
| `CustomerRepository.cs` | `ToListAsync()` before `Skip/Take` — full table loaded into memory |
| `CustomerQueryService.cs` | `CustomerQueryBuilder` is unnecessary abstraction at this project scale |
| `CustomerQueryService.cs` | `query.Sort` captured but never passed to repository (bug) |
| `CustomersController.cs` | No guard for `pageNumber <= 0` or `pageSize <= 0` |
| `CustomersController.cs` | `pageSize > 100` clamped but no lower bound — `pageSize=0` causes divide-by-zero in `TotalPages` |
| `Program.cs` | `CustomerQueryService` registered as concrete type — should be behind an interface |
