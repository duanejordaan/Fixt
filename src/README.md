# Fixt Backend API

South African Construction & Trades Marketplace Platform - .NET 8 Backend

## Architecture

This solution follows **Clean Architecture** with **Domain-Driven Design** principles:

```
src/
├── Fixt.Domain/           # Core domain entities, enums, value objects (no dependencies)
├── Fixt.Application/      # Application services, interfaces, DTOs (depends on Domain)
├── Fixt.Infrastructure/   # External services, payment providers (depends on Application)
├── Fixt.Persistence/      # EF Core DbContext, repositories (depends on Application)
└── Fixt.Api/              # ASP.NET Core Web API (depends on all layers)
```

## Prerequisites

- .NET 8 SDK
- SQL Server (LocalDB, SQL Server, or Azure SQL)

## Getting Started

1. **Restore packages:**
   ```bash
   dotnet restore
   ```

2. **Update database connection string** in `appsettings.Development.json`

3. **Apply migrations:**
   ```bash
   dotnet ef database update --project Fixt.Persistence --startup-project Fixt.Api
   ```

4. **Run the API:**
   ```bash
   dotnet run --project Fixt.Api
   ```

5. **Access Swagger UI:** https://localhost:5001/swagger

## Project Structure

### Fixt.Domain
- `Common/` - Base entities (BaseEntity, AuditableEntity)
- `Entities/` - Core domain entities (User, Job, Quote, Escrow, Wallet, etc.)
- `Enums/` - Domain enums (JobStatus, QuoteStatus, TransactionType, etc.)

### Fixt.Application
- `Common/` - Result types, PagedResult
- `DTOs/` - Data transfer objects
- `Interfaces/Repositories/` - Repository interfaces
- `Interfaces/Services/` - Service interfaces (IPaymentProvider, IAuthService, etc.)

### Fixt.Infrastructure
- `Services/` - External service implementations
- `Payments/` - Payment provider implementations

### Fixt.Persistence
- `Configurations/` - EF Core entity configurations
- `Repositories/` - Repository implementations
- `Migrations/` - EF Core migrations

### Fixt.Api
- `Controllers/` - API controllers
- `Services/` - API-specific services

## Key Domain Concepts

From the PRD, the core domain objects are:
- **User** - Base user with role-based profiles
- **ClientProfile** - Posts jobs, funds escrow, approves milestones
- **TradieProfile** - Licensed service provider, manages subcontractors
- **SubcontractorProfile** - Invited by tradies, never interacts with clients
- **Job** - Job posting with lifecycle status
- **Quote** - Tradie quote for a job
- **Milestone** - Job milestone with amount and status
- **EscrowAccount** - Holds client funds until work approved
- **Wallet** - Tradie wallet for released funds
- **Transaction** - Immutable ledger entry for all money movement
- **Payout** - Withdrawal or subcontractor payment

## Non-Negotiable Engineering Rules

1. Ledger-based money model
2. Idempotency on payment endpoints
3. Row-level locking on financial mutations
4. Full audit logging
5. No direct balance mutation without ledger entry

## Development Phases

- **Phase 1 (MVP):** Auth, User roles, Job posting, Quoting, Messaging ✅
- **Phase 2:** Escrow, Wallet, Basic withdrawal ✅
- **Phase 3:** Milestones, Partial releases, Subcontractor system
- **Phase 4:** Reviews, Disputes, Admin dashboards, Fraud monitoring

## Phase 2 API Endpoints

### Escrow Management

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/jobs/{jobId}/escrow` | GET | Get escrow details for a job |
| `/api/jobs/{jobId}/escrow/transactions` | GET | Get escrow transaction history |
| `/api/jobs/{jobId}/escrow/fund` | POST | Initiate escrow funding (Client) |
| `/api/jobs/{jobId}/escrow/release` | POST | Release funds to tradie wallet (Client) |
| `/api/jobs/{jobId}/escrow/refund` | POST | Refund escrow to client |
| `/api/jobs/{jobId}/escrow/status` | GET | Check escrow funding status |
| `/api/webhooks/escrow/funded` | POST | Payment provider callback |

### Wallet Management

| Endpoint | Method | Description |
|----------|--------|-------------|
| `/api/wallet` | GET | Get current tradie's wallet |
| `/api/wallet/summary` | GET | Get wallet balance summary |
| `/api/wallet/transactions` | GET | Get transaction history (paginated) |
| `/api/wallet/withdraw` | POST | Request withdrawal |
| `/api/wallet/withdrawals` | GET | Get withdrawal history |
| `/api/wallet/withdrawals/{payoutId}` | GET | Get withdrawal details |
| `/api/wallet/withdrawals/{payoutId}/cancel` | POST | Cancel pending withdrawal |
| `/api/webhooks/payout/completed` | POST | Payout completion callback |
| `/api/webhooks/payout/failed` | POST | Payout failure callback |

### Payment Flow

1. Client accepts a quote → Escrow account is created
2. Client funds escrow via payment provider → Job status changes to InProgress
3. Work is completed → Client releases escrow to tradie wallet
4. Tradie requests withdrawal → Funds are paid out via EFT/eWallet

All financial operations are:
- **Idempotent** - Use idempotency keys to prevent duplicate transactions
- **Ledger-based** - Every balance change creates an immutable Transaction record
- **Row-locked** - Financial mutations use database-level locking
