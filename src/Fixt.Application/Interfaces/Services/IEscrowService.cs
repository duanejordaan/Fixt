using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing escrow accounts.
/// All operations must be idempotent and create ledger entries.
/// </summary>
public interface IEscrowService
{
    /// <summary>
    /// Create an escrow account for a job (called when quote is accepted).
    /// </summary>
    Task<Result<EscrowDto>> CreateEscrowAccountAsync(
        Guid jobId,
        decimal totalAmount,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get escrow details for a job.
    /// </summary>
    Task<Result<EscrowDto>> GetEscrowByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get escrow with transaction history.
    /// </summary>
    Task<Result<EscrowDto>> GetEscrowWithTransactionsAsync(
        Guid escrowId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get transactions for an escrow account.
    /// </summary>
    Task<Result<IReadOnlyList<EscrowTransactionDto>>> GetEscrowTransactionsAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Initiate escrow funding via payment provider.
    /// Returns redirect URL for payment.
    /// </summary>
    Task<Result<FundEscrowResponse>> InitiateFundingAsync(
        Guid userId,
        Guid jobId,
        FundEscrowRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Confirm funding after payment provider callback.
    /// Creates EscrowDeposit transaction and updates balances.
    /// </summary>
    Task<Result<EscrowDto>> ConfirmFundingAsync(
        Guid jobId,
        string externalReference,
        decimal amount,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Release escrow funds to tradie wallet.
    /// Creates EscrowRelease transaction.
    /// Client only.
    /// </summary>
    Task<Result<ReleaseEscrowResponse>> ReleaseToWalletAsync(
        Guid userId,
        Guid jobId,
        ReleaseEscrowRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Refund escrow funds to client.
    /// Creates EscrowRefund transaction.
    /// </summary>
    Task<Result<EscrowDto>> RefundToClientAsync(
        Guid userId,
        Guid jobId,
        RefundEscrowRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if escrow is fully funded for a job.
    /// </summary>
    Task<Result<bool>> IsFullyFundedAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);
}
