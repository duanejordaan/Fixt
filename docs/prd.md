# MASTER PRD FOR CURSOR

## South African Construction & Trades Marketplace Platform

> **Purpose of this document**
> This PRD is written specifically to give **Cursor (AI coding assistant)** full, persistent context of what is being built.
> This project will be developed **in stages**, not as a one‑shot build. Cursor must treat this as a long‑running product with evolving requirements.

Cursor should:

* Always refer back to this PRD for architectural intent
* Avoid shortcuts that break escrow, trust, or accountability
* Prefer extensible, production‑grade solutions over hacks

---

# 1. PRODUCT OVERVIEW

## 0. TECH STACK (LOCKED DECISION)

> This section defines the **authoritative technology stack** for the platform. Cursor must NOT propose alternative stacks unless explicitly instructed.

### 0.1 Platform Overview

* **Web Platform:** Next.js (App Router)
* **Mobile App:** Flutter
* **Backend API:** .NET 8 (ASP.NET Core Web API)
* **Database:** Azure SQL (SQL Server)
* **Architecture Style:** Clean Architecture + Domain-Driven Design principles

---

### 0.2 Frontend – Web

* Framework: **Next.js 14+ (App Router)**
* Language: TypeScript
* Styling: Tailwind CSS + shadcn/ui
* Auth handling: JWT via **HttpOnly cookies**
* Routing separation:

  * `/` → Marketing site (public)
  * `/app/*` → Authenticated product
  * `/admin/*` → Admin portal

---

### 0.3 Frontend – Mobile

* Framework: **Flutter**
* State Management: Riverpod
* Networking: Dio
* Secure storage: Keychain / Keystore
* Auth: JWT + refresh token flow (shared with web)

---

### 0.4 Backend API

* Runtime: .NET 8 (LTS)
* Framework: ASP.NET Core Web API
* ORM: Entity Framework Core 8
* Validation: FluentValidation
* Auth: ASP.NET Core Identity + JWT
* Background jobs: Hangfire (initially)
* Realtime (later phase): SignalR

---

### 0.5 Database

* Engine: **Azure SQL (SQL Server)**
* Strategy:

  * Ledger-based financial model (Escrow, Wallet, Payout)
  * Transactions are immutable
  * Cached balances allowed only with reconciliation

---

### 0.6 Payments & Escrow Architecture

* Internal abstraction layer:

  * `IPaymentProvider`
* External PSP: TBD (must support SA EFT, Instant EFT, eWallet)
* Escrow logic handled internally
* All payment operations must be:

  * Idempotent
  * Auditable
  * Reversible (via compensating transactions)

---

### 0.7 Infrastructure & DevOps

* Hosting: Azure App Service
* Storage: Azure Blob Storage
* Secrets: Azure Key Vault
* Monitoring: Application Insights
* CI/CD: GitHub Actions or Azure DevOps

---

### 0.8 Non-Negotiable Engineering Rules

Cursor must enforce:

1. Ledger-based money model
2. Idempotency on payment endpoints
3. Row-level locking on financial mutations
4. Full audit logging
5. No direct balance mutation without ledger entry

---

# 1. PRODUCT OVERVIEW

## 1.1 Product Vision

Build **South Africa’s construction trust and payments platform**.

This is NOT just a marketplace.
It is **infrastructure** for:

* Trust
* Payments
* Accountability
* Workforce management

The platform connects:

* Clients (homeowners & businesses)
* Verified tradies (licensed service providers)
* Subcontractors (often informal workers)

With **escrow, milestone payments, wallets, withdrawals, and subcontractor payouts** built into the core.

---

## 1.2 Core Problems Being Solved

South African construction suffers from:

* Deposit fraud
* Contractors disappearing
* Poor workmanship with no recourse
* Fake reviews and unverified tradies
* Cash‑based subcontractors with zero audit trail

The platform must **systematically remove these risks**.

---

# 2. NON‑NEGOTIABLE PRODUCT PRINCIPLES

Cursor must treat these as constraints:

1. **Escrow first** — payments are never simple transfers
2. **No work = no release**
3. **Responsibility stays with licensed tradie** (even when subcontracting)
4. **Everything is auditable**
5. **South African payment reality** (EFT, Instant EFT, eWallets)
6. **Mobile‑first, but web‑capable**
7. **Built for staged rollout**

If a proposed feature violates any of the above, Cursor must stop and flag it.

---

# 3. USER ROLES

## 3.1 Client

* Posts jobs
* Receives quotes
* Funds escrow
* Approves milestones
* Releases payments
* Leaves reviews

## 3.2 Tradie (Licensed)

* Receives job leads
* Submits quotes
* Manages jobs
* Assigns subcontractors
* Receives escrow funds into wallet
* Pays subcontractors
* Withdraws funds

## 3.3 Subcontractor (Not Licensed)

* Is invited by tradie
* Completes assigned tasks
* Gets paid by tradie
* NEVER interacts with client

## 3.4 Admin

* Verifies tradies
* Oversees escrow
* Resolves disputes
* Approves withdrawals
* Freezes accounts

---

# 4. CORE DOMAIN OBJECTS (MENTAL MODEL)

Cursor should model the system around these objects:

* User
* ClientProfile
* TradieProfile
* SubcontractorProfile
* Job
* Quote
* Milestone
* EscrowAccount
* Wallet
* Transaction
* Payout
* Review
* Dispute

These should be **explicit entities**, not loosely implied.

---

# 5. ESCROW & PAYMENTS (CRITICAL)

## 5.1 Escrow Rules

* Client funds escrow BEFORE work starts
* Escrow can be funded fully or per milestone
* Escrow funds are locked until approval
* Platform never treats escrow as tradie balance

## 5.2 Milestones

* Jobs may have 0..n milestones
* Each milestone has:

  * Amount
  * Status
  * Evidence (photos, notes)
* Client approval required to release

## 5.3 Wallet

* Tradies receive released funds into wallet
* Wallet supports:

  * Balance
  * Pending funds
  * Transaction history

## 5.4 Withdrawals

Supported:

* Bank EFT
* Instant EFT
* eWallet payouts

Rules:

* KYC required
* Minimum thresholds
* Admin approval optional per config

---

# 6. SUBCONTRACTOR SYSTEM (KEY DIFFERENTIATOR)

## 6.1 Responsibility Model

* Subcontractors are invisible to clients
* Licensed tradie is 100% accountable
* Platform enforces this legally & logically

## 6.2 Subcontractor Capabilities

* Receive task assignments
* Upload proof of work
* Receive payments (EFT/eWallet)

## 6.3 Payments to Subcontractors

* Always paid FROM tradie wallet
* Never directly from escrow
* Full audit trail required

---

# 7. REVIEWS & TRUST LOOP

* Only completed jobs can be reviewed
* Reviews are tied to real escrow transactions
* Reviews affect tradie ranking & visibility

---

# 8. STAGED DEVELOPMENT PLAN

Cursor must expect incremental builds.

## Phase 1 — Foundation (MVP)

* Auth
* User roles
* Job posting
* Quoting
* Messaging

## Phase 2 — Payments Core

* Escrow (no milestones initially)
* Wallet
* Basic withdrawal

## Phase 3 — Advanced Payments

* Milestones
* Partial releases
* Subcontractor system

## Phase 4 — Trust & Scale

* Reviews
* Disputes
* Admin dashboards
* Fraud monitoring

---

# 9. TECHNICAL GUIDELINES FOR CURSOR

* Prefer clean domain‑driven design
* Avoid hard‑coding payment logic
* All money movement must be logged
* Never skip validation for speed
* Build APIs that can evolve

Cursor should always ask:

> “Will this break escrow integrity later?”

---

# 10. WHAT CURSOR SHOULD *NOT* DO

❌ Do not collapse roles into one user model
❌ Do not shortcut escrow as a boolean flag
❌ Do not expose subcontractors to clients
❌ Do not allow payments without audit logs
❌ Do not assume non‑SA payment methods

---

# 11. HOW TO USE THIS PRD IN CURSOR

Every task prompt should begin with:

> “Refer to the Master PRD.”

If Cursor detects ambiguity:

* Ask clarifying questions
* Propose options, not assumptions

---

# 12. SUCCESS DEFINITION

This platform succeeds when:

* Clients trust it more than word‑of‑mouth
* Tradies stop chasing payments
* Subcontractors get paid reliably
* Fraud becomes structurally difficult

---

# END OF MASTER PRD

Cursor must treat this as the authoritative product context for all future work.
