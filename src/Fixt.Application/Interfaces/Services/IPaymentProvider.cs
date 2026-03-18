using Fixt.Application.Common;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Payment provider abstraction for SA payment methods.
/// Implementation will be for the chosen PSP (TBD).
/// All operations must be idempotent and auditable.
/// </summary>
public interface IPaymentProvider
{
    /// <summary>
    /// Initiate a payment collection from client (for escrow funding).
    /// </summary>
    Task<Result<PaymentInitiationResult>> InitiatePaymentAsync(
        PaymentInitiationRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check status of a payment.
    /// </summary>
    Task<Result<PaymentStatus>> GetPaymentStatusAsync(
        string externalReference,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Process a payout (withdrawal or subcontractor payment).
    /// </summary>
    Task<Result<PayoutResult>> ProcessPayoutAsync(
        PayoutRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check status of a payout.
    /// </summary>
    Task<Result<PayoutStatus>> GetPayoutStatusAsync(
        string externalReference,
        CancellationToken cancellationToken = default);
}

public record PaymentInitiationRequest(
    string IdempotencyKey,
    decimal Amount,
    string Currency,
    string Description,
    string? ReturnUrl,
    string? WebhookUrl,
    Dictionary<string, string>? Metadata);

public record PaymentInitiationResult(
    string ExternalReference,
    string? RedirectUrl,
    string Status);

public record PayoutRequest(
    string IdempotencyKey,
    decimal Amount,
    string Currency,
    WithdrawalMethod Method,
    string? BankName,
    string? BankAccountNumber,
    string? BankBranchCode,
    string? BankAccountHolderName,
    string? EWalletNumber,
    string Description,
    Dictionary<string, string>? Metadata);

public record PayoutResult(
    string ExternalReference,
    string Status);

public enum PaymentStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Cancelled
}

public enum PayoutStatus
{
    Pending,
    Processing,
    Completed,
    Failed,
    Cancelled
}
