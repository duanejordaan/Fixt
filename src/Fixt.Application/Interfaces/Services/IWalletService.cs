using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing tradie wallets and withdrawals.
/// All balance changes must go through the transaction ledger.
/// </summary>
public interface IWalletService
{
    /// <summary>
    /// Get or create wallet for a tradie profile.
    /// </summary>
    Task<Result<WalletDto>> GetOrCreateWalletAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get wallet for the current user (tradie).
    /// </summary>
    Task<Result<WalletDto>> GetWalletAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get wallet by ID.
    /// </summary>
    Task<Result<WalletDto>> GetWalletByIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get transaction history for a wallet.
    /// </summary>
    Task<Result<PagedResult<WalletTransactionDto>>> GetTransactionsAsync(
        Guid userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Credit wallet (internal use - called during escrow release).
    /// Creates transaction ledger entry.
    /// </summary>
    Task<Result<WalletDto>> CreditWalletAsync(
        Guid walletId,
        decimal amount,
        string referenceNumber,
        string description,
        Guid? escrowAccountId = null,
        Guid? milestoneId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Request withdrawal from wallet.
    /// Creates Withdrawal transaction and Payout record.
    /// </summary>
    Task<Result<PayoutDto>> RequestWithdrawalAsync(
        Guid userId,
        WithdrawalRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get withdrawal/payout history.
    /// </summary>
    Task<Result<IReadOnlyList<PayoutSummaryDto>>> GetWithdrawalsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get payout details by ID.
    /// </summary>
    Task<Result<PayoutDto>> GetPayoutByIdAsync(
        Guid payoutId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Process payout completion (called by payment provider callback).
    /// </summary>
    Task<Result<PayoutDto>> CompletePayoutAsync(
        Guid payoutId,
        string externalReference,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Handle payout failure.
    /// Reverses the withdrawal transaction and restores balance.
    /// </summary>
    Task<Result<PayoutDto>> FailPayoutAsync(
        Guid payoutId,
        string failureReason,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a pending withdrawal (user initiated).
    /// </summary>
    Task<Result<PayoutDto>> CancelWithdrawalAsync(
        Guid userId,
        Guid payoutId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Check if wallet has sufficient balance for withdrawal.
    /// </summary>
    Task<Result<bool>> HasSufficientBalanceAsync(
        Guid walletId,
        decimal amount,
        CancellationToken cancellationToken = default);
}
