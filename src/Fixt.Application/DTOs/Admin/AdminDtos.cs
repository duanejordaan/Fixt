using Fixt.Domain.Enums;

namespace Fixt.Application.DTOs.Admin;

// ── Dashboard DTOs ──────────────────────────────────────────────

public record DashboardStatsDto(
    int TotalUsers,
    int TotalClients,
    int TotalTradies,
    int TotalSubcontractors,
    int TotalAdmins,
    int ActiveJobs,
    int CompletedJobs,
    int TotalJobs,
    decimal TotalEscrowHeld,
    int PendingDisputes,
    int PendingWithdrawals,
    int PendingVerifications,
    decimal TotalRevenue,
    DateTime GeneratedAt);

public record RecentActivityDto(
    string Type,
    string Description,
    string? ReferenceId,
    DateTime OccurredAt);

// ── User Management DTOs ────────────────────────────────────────

public record AdminUserListDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string Role,
    bool IsActive,
    bool EmailConfirmed,
    bool WalletFrozen,
    DateTime CreatedAt,
    DateTime? LastLoginAt);

public record AdminUserDetailDto(
    Guid Id,
    string Email,
    string FirstName,
    string LastName,
    string? PhoneNumber,
    string Role,
    bool IsActive,
    bool EmailConfirmed,
    DateTime CreatedAt,
    DateTime? LastLoginAt,
    AdminClientProfileDto? ClientProfile,
    AdminTradieProfileDto? TradieProfile,
    AdminWalletSummaryDto? Wallet,
    int TotalJobs,
    int TotalReviews,
    int TotalDisputes);

public record AdminClientProfileDto(
    Guid Id,
    string? CompanyName,
    string? City,
    string? Province,
    VerificationStatus VerificationStatus);

public record AdminTradieProfileDto(
    Guid Id,
    string BusinessName,
    string PrimaryTrade,
    int YearsExperience,
    VerificationStatus VerificationStatus,
    VerificationStatus KycStatus,
    decimal AverageRating,
    int TotalReviews,
    int CompletedJobs,
    DateTime? VerifiedAt);

public record AdminWalletSummaryDto(
    Guid Id,
    decimal AvailableBalance,
    decimal PendingBalance,
    decimal TotalEarnings,
    decimal TotalWithdrawals,
    bool IsFrozen,
    string? FreezeReason,
    DateTime? FrozenAt);

public record FreezeAccountRequest(string Reason);
public record ChangeRoleRequest(string NewRole);

// ── Tradie Verification DTOs ────────────────────────────────────

public record AdminTradieListDto(
    Guid Id,
    Guid UserId,
    string UserName,
    string UserEmail,
    string BusinessName,
    string PrimaryTrade,
    string? AdditionalTrades,
    int YearsExperience,
    VerificationStatus VerificationStatus,
    VerificationStatus KycStatus,
    decimal AverageRating,
    int TotalReviews,
    int CompletedJobs,
    DateTime CreatedAt,
    DateTime? VerifiedAt);

public record VerifyTradieRequest(string? Notes);
public record RejectTradieRequest(string Reason);

// ── Dispute DTOs ────────────────────────────────────────────────

public record AdminDisputeListDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    string RaisedByName,
    string Category,
    DisputeStatus Status,
    Guid? AssignedToAdminId,
    string? AssignedToAdminName,
    DateTime CreatedAt,
    DateTime? AssignedAt,
    DateTime? ResolvedAt);

public record AdminDisputeDetailDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    Guid RaisedByUserId,
    string RaisedByName,
    string Category,
    string Description,
    string? DesiredResolution,
    string? EvidenceUrls,
    DisputeStatus Status,
    Guid? AssignedToAdminId,
    string? AssignedToAdminName,
    DateTime? AssignedAt,
    DateTime? ResolvedAt,
    string? Resolution,
    string? ResolutionNotes,
    DateTime CreatedAt);

public record AssignDisputeRequest(Guid AdminId);
public record ResolveDisputeRequest(string Resolution, string? ResolutionNotes);

// ── Escrow DTOs ─────────────────────────────────────────────────

public record AdminEscrowListDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    decimal TotalAmount,
    decimal FundedAmount,
    decimal HeldAmount,
    decimal ReleasedAmount,
    decimal RefundedAmount,
    bool IsFullyFunded,
    bool IsClosed,
    DateTime CreatedAt);

public record AdminEscrowDetailDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    decimal TotalAmount,
    decimal FundedAmount,
    decimal HeldAmount,
    decimal ReleasedAmount,
    decimal RefundedAmount,
    bool IsFullyFunded,
    bool IsClosed,
    DateTime? FullyFundedAt,
    DateTime? ClosedAt,
    DateTime CreatedAt,
    IReadOnlyList<EscrowTransactionDto> Transactions);

public record EscrowTransactionDto(
    Guid Id,
    string ReferenceNumber,
    TransactionType Type,
    decimal Amount,
    string Description,
    DateTime CreatedAt);

// ── Withdrawal DTOs ─────────────────────────────────────────────

public record AdminWithdrawalListDto(
    Guid Id,
    Guid WalletId,
    string TradieName,
    decimal Amount,
    decimal FeeAmount,
    decimal NetAmount,
    WithdrawalMethod Method,
    WithdrawalStatus Status,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? CompletedAt);

public record AdminWithdrawalDetailDto(
    Guid Id,
    Guid WalletId,
    string TradieName,
    decimal WalletBalance,
    decimal Amount,
    decimal FeeAmount,
    decimal NetAmount,
    WithdrawalMethod Method,
    WithdrawalStatus Status,
    string? BankName,
    string? BankAccountNumber,
    string? EWalletNumber,
    string? ExternalReference,
    string? Description,
    string? FailureReason,
    DateTime CreatedAt,
    DateTime? ApprovedAt,
    DateTime? ProcessedAt,
    DateTime? CompletedAt,
    DateTime? FailedAt);

public record RejectWithdrawalRequest(string Reason);

// ── Job DTOs ────────────────────────────────────────────────────

public record AdminJobListDto(
    Guid Id,
    string Title,
    string ClientName,
    string? TradieName,
    string Category,
    string City,
    string Province,
    JobStatus Status,
    decimal? BudgetMin,
    decimal? BudgetMax,
    int QuoteCount,
    DateTime CreatedAt);

public record AdminJobDetailDto(
    Guid Id,
    string Title,
    string Description,
    string ClientName,
    Guid ClientProfileId,
    string Category,
    string Address,
    string City,
    string Province,
    string? PostalCode,
    decimal? BudgetMin,
    decimal? BudgetMax,
    string? Urgency,
    JobStatus Status,
    DateTime CreatedAt,
    DateTime? PublishedAt,
    int QuoteCount,
    Guid? AcceptedQuoteId,
    bool HasEscrow,
    bool HasDispute);

// ── Review DTOs ─────────────────────────────────────────────────

public record AdminReviewListDto(
    Guid Id,
    Guid JobId,
    string JobTitle,
    string ClientName,
    string TradieBusinessName,
    int Rating,
    string? Comment,
    bool IsVisible,
    DateTime CreatedAt);

// ── Fraud DTOs ──────────────────────────────────────────────────

public record FraudAlertDto(
    string AlertType,
    string Severity,
    string Description,
    string? EntityType,
    Guid? EntityId,
    string? UserName,
    decimal? Amount,
    DateTime DetectedAt);

public record AdminTransactionDto(
    Guid Id,
    string ReferenceNumber,
    TransactionType Type,
    decimal Amount,
    string Description,
    Guid? WalletId,
    Guid? EscrowAccountId,
    decimal? BalanceAfter,
    DateTime CreatedAt);

// ── Common ──────────────────────────────────────────────────────

public record AdminPagedResult<T>(
    IReadOnlyList<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages,
    bool HasNextPage,
    bool HasPreviousPage);
