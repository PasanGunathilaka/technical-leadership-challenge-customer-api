# Technical Leadership Challenge — Customer REST API

A production-quality Customer CRUD API built with **.NET 10** and **Clean Architecture** inside a single project.  
Used as a code-review training exercise: three branches demonstrate a clean baseline, a junior-level PR, and a mid-level optimization PR.

---

## Architecture

All layers live in one `.csproj` but are strictly separated by folder:

```
CustomerAPI/
├── Domain/               # Enterprise business rules — no dependencies
│   ├── Entities/         # Customer (private setters, factory method)
│   └── Exceptions/       # Typed domain exceptions
├── Application/          # Use-case orchestration — depends only on Domain
│   ├── Common/           # ApiResponse<T> wrapper
│   ├── DTOs/             # Request / response records
│   ├── Interfaces/       # ICustomerRepository, ICustomerService
│   ├── Services/         # CustomerService (business logic)
│   └── Validators/       # FluentValidation validators
├── Infrastructure/       # EF Core, repositories — implements Application interfaces
│   ├── Persistence/      # AppDbContext (InMemory)
│   └── Repositories/     # CustomerRepository
└── API/                  # HTTP layer — depends on Application
    ├── Controllers/      # CustomersController
    └── Middleware/       # Global exception handler
```

**Dependency flow:** `API → Application → Domain` (Infrastructure also → Domain via EF)

---

## Tech Stack

| Concern | Library |
|---|---|
| Framework | ASP.NET Core 10 |
| ORM | EF Core 10 (InMemory) |
| Validation | FluentValidation 11 |
| API Docs | Microsoft.AspNetCore.OpenApi + Scalar |

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- (Optional) GitHub CLI `gh` for raising PRs

---

## Getting Started

```bash
cd CustomerAPI
dotnet restore
dotnet run
```

Once running, open the interactive API docs at:

```
https://localhost:PORT/scalar/v1
```

The raw OpenAPI JSON is at `/openapi/v1.json`.

---

## API Endpoints

| Method | Route | Description |
|---|---|---|
| `GET` | `/api/customers` | List all active customers |
| `GET` | `/api/customers/{id}` | Get customer by ID |
| `POST` | `/api/customers` | Create a new customer |
| `PUT` | `/api/customers/{id}` | Update an existing customer |
| `DELETE` | `/api/customers/{id}` | Delete a customer |

### Sample `POST /api/customers` body

```json
{
  "firstName": "Jane",
  "lastName": "Smith",
  "email": "jane.smith@example.com",
  "phone": "+1 555-0100"
}
```

### Response envelope

All responses are wrapped in `ApiResponse<T>`:

```json
{
  "success": true,
  "data": { ... },
  "message": "Customer created successfully.",
  "errors": null
}
```

---

## Branches — Code Review Exercise

| Branch | Simulates | Purpose |
|---|---|---|
| `main` | Senior / clean baseline | Reference implementation |
| `feature/junior-customer-registration` | Junior developer | Find & discuss issues |
| `fix/mid-level-query-optimization` | Mid-level developer | Subtler review exercise |

See the PR descriptions on GitHub for the review checklist.

---

## Running the Branches

```bash
# Verify main builds cleanly
git checkout main
dotnet build

# Switch to junior PR branch
git checkout feature/junior-customer-registration
dotnet build   # still compiles — the bugs are logical, not syntax

# Switch to mid-level PR branch
git checkout fix/mid-level-query-optimization
dotnet build
```
