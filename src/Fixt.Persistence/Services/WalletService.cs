using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Persistence.Services;

/// <summary>
/// Service for managing tradie wallets and withdrawals.
/// All balance changes go through the transaction ledger.
/// Uses IUnitOfWork for Clean Architecture boundary and explicit transaction control.
/// </summary>
public class WalletService : IWalletService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentProvider _paymentProvider;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;

    // Configurable settings - would typically come from configuration
    private const decimal MinimumWithdrawalAmount = 100m; // R100 minimum
    private const decimal WithdrawalFeePercentage = 0m; // 0% fee for now
    private const bool RequireAdminApproval = false; // Auto-approve for now

    public WalletService(
        IUnitOfWork unitOfWork,
        IPaymentProvider paymentProvider,
        INotificationService notificationService,
        IDateTimeService dateTimeService)
    {
        _unitOfWork = unitOfWork;
        _paymentProvider = paymentProvider;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
    }

    public async Task<Result<WalletDto>> GetOrCreateWalletAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfileId, cancellationToken);
        
        if (wallet == null)
        {
            wallet = new Wallet
            {
                TradieProfileId = tradieProfileId,
                AvailableBalance = 0,
                PendingBalance = 0,
                TotalEarnings = 0,
                TotalWithdrawals = 0,
                TotalSubcontractorPayouts = 0,
                IsFrozen = false
            };

            await _unitOfWork.Wallets.AddAsync(wallet, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result.Success(MapToDto(wallet));
    }

    public async Task<Result<WalletDto>> GetWalletAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _unitOfWork.TradieProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<WalletDto>("Tradie profile not found.");

        return await GetOrCreateWalletAsync(tradieProfile.Id, cancellationToken);
    }

    public async Task<Result<WalletDto>> GetWalletByIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId, cancellationToken);
        if (wallet == null)
            return Result.Failure<WalletDto>("Wallet not found.");

        return Result.Success(MapToDto(wallet));
    }

    public async Task<Result<PagedResult<WalletTransactionDto>>> GetTransactionsAsync(
        Guid userId,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _unitOfWork.TradieProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<PagedResult<WalletTransactionDto>>("Tradie profile not found.");

        var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
        if (wallet == null)
            return Result.Failure<PagedResult<WalletTransactionDto>>("Wallet not found.");

        var allTransactions = await _unitOfWork.Transactions.GetByWalletIdAsync(wallet.Id, cancellationToken);
        
        var totalCount = allTransactions.Count;
        var items = allTransactions
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(MapToTransactionDto)
            .ToList();

        return Result.Success(new PagedResult<WalletTransactionDto>(items, totalCount, page, pageSize));
    }

    public async Task<Result<WalletDto>> CreditWalletAsync(
        Guid walletId,
        decimal amount,
        string referenceNumber,
        string description,
        Guid? escrowAccountId = null,
        Guid? milestoneId = null,
        CancellationToken cancellationToken = default)
    {
        // Check idempotency first
        var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
        if (existingTransaction != null)
        {
            var currentWallet = await _unitOfWork.Wallets.GetByIdAsync(walletId, cancellationToken);
            return Result.Success(MapToDto(currentWallet!));
        }

        // Use row-level lock
        var wallet = await _unitOfWork.Wallets.GetForUpdateAsync(walletId, cancellationToken);
        if (wallet == null)
            return Result.Failure<WalletDto>("Wallet not found.");

        if (wallet.IsFrozen)
            return Result.Failure<WalletDto>("Wallet is frozen. Cannot credit funds.");

        // Create transaction
        var transaction = new Transaction
        {
            ReferenceNumber = referenceNumber,
            Type = TransactionType.EscrowRelease,
            Amount = amount,
            Currency = "ZAR",
            Description = description,
            WalletId = walletId,
            EscrowAccountId = escrowAccountId,
            MilestoneId = milestoneId,
            BalanceAfter = wallet.AvailableBalance + amount
        };

        // Update wallet
        wallet.AvailableBalance += amount;
        wallet.TotalEarnings += amount;

        await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
        _unitOfWork.Wallets.Update(wallet);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(wallet));
    }

    public async Task<Result<PayoutDto>> RequestWithdrawalAsync(
        Guid userId,
        WithdrawalRequest request,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _unitOfWork.TradieProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<PayoutDto>("Tradie profile not found.");

        // Validate minimum amount
        if (request.Amount < MinimumWithdrawalAmount)
            return Result.Failure<PayoutDto>($"Minimum withdrawal amount is {MinimumWithdrawalAmount:C}.");

        // Validate payment method details
        var validationResult = ValidateWithdrawalRequest(request);
        if (validationResult.IsFailure)
            return Result.Failure<PayoutDto>(validationResult.Error!);

        // Check idempotency
        var referenceNumber = GenerateReferenceNumber(request.IdempotencyKey, "WITHDRAW");
        var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
        if (existingTransaction != null && existingTransaction.PayoutId.HasValue)
        {
            var existingPayout = await _unitOfWork.Payouts.GetByIdAsync(existingTransaction.PayoutId.Value, cancellationToken);
            if (existingPayout != null)
                return Result.Success(MapToPayoutDto(existingPayout));
        }

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock on wallet
            var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>("Wallet not found.");
            }

            wallet = await _unitOfWork.Wallets.GetForUpdateAsync(wallet.Id, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>("Wallet not found.");
            }

            if (wallet.IsFrozen)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>($"Wallet is frozen: {wallet.FreezeReason}");
            }

            if (wallet.AvailableBalance < request.Amount)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>($"Insufficient balance. Available: {wallet.AvailableBalance:C}");
            }

            // Calculate fee
            var feeAmount = request.Amount * WithdrawalFeePercentage;
            var netAmount = request.Amount - feeAmount;

            // Create payout record
            var payout = new Payout
            {
                WalletId = wallet.Id,
                Amount = request.Amount,
                FeeAmount = feeAmount,
                NetAmount = netAmount,
                Method = request.Method,
                Status = RequireAdminApproval ? WithdrawalStatus.AwaitingApproval : WithdrawalStatus.Pending,
                BankName = request.BankName,
                BankAccountNumber = request.BankAccountNumber,
                BankBranchCode = request.BankBranchCode,
                BankAccountHolderName = request.BankAccountHolderName,
                EWalletNumber = request.EWalletNumber,
                Description = $"Withdrawal via {request.Method}"
            };

            await _unitOfWork.Payouts.AddAsync(payout, cancellationToken);

            // Create withdrawal transaction
            var transaction = new Transaction
            {
                ReferenceNumber = referenceNumber,
                Type = TransactionType.Withdrawal,
                Amount = request.Amount,
                Currency = "ZAR",
                Description = $"Withdrawal request - {request.Method}",
                WalletId = wallet.Id,
                PayoutId = payout.Id,
                BalanceAfter = wallet.AvailableBalance - request.Amount
            };

            // Update wallet balances
            wallet.AvailableBalance -= request.Amount;
            wallet.PendingBalance += request.Amount;

            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // If no admin approval required, initiate the payout (outside transaction)
            if (!RequireAdminApproval)
            {
                await ProcessPayoutWithProviderAsync(payout, request, cancellationToken);
            }

            return Result.Success(MapToPayoutDto(payout));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<IReadOnlyList<PayoutSummaryDto>>> GetWithdrawalsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _unitOfWork.TradieProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<IReadOnlyList<PayoutSummaryDto>>("Tradie profile not found.");

        var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
        if (wallet == null)
            return Result.Failure<IReadOnlyList<PayoutSummaryDto>>("Wallet not found.");

        var payouts = await _unitOfWork.Payouts.GetByWalletIdAsync(wallet.Id, cancellationToken);
        var dtos = payouts.Select(MapToPayoutSummaryDto).ToList();

        return Result.Success<IReadOnlyList<PayoutSummaryDto>>(dtos);
    }

    public async Task<Result<PayoutDto>> GetPayoutByIdAsync(
        Guid payoutId,
        CancellationToken cancellationToken = default)
    {
        var payout = await _unitOfWork.Payouts.GetByIdAsync(payoutId, cancellationToken);
        if (payout == null)
            return Result.Failure<PayoutDto>("Payout not found.");

        return Result.Success(MapToPayoutDto(payout));
    }

    public async Task<Result<PayoutDto>> CompletePayoutAsync(
        Guid payoutId,
        string externalReference,
        CancellationToken cancellationToken = default)
    {
        var payout = await _unitOfWork.Payouts.GetWithTransactionsAsync(payoutId, cancellationToken);
        if (payout == null)
            return Result.Failure<PayoutDto>("Payout not found.");

        if (payout.Status == WithdrawalStatus.Completed)
            return Result.Success(MapToPayoutDto(payout)); // Idempotent

        if (payout.Status != WithdrawalStatus.Processing && payout.Status != WithdrawalStatus.Pending)
            return Result.Failure<PayoutDto>($"Cannot complete payout in {payout.Status} status.");

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock on wallet
            var wallet = await _unitOfWork.Wallets.GetForUpdateAsync(payout.WalletId, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>("Wallet not found.");
            }

            payout.Status = WithdrawalStatus.Completed;
            payout.ExternalReference = externalReference;
            payout.CompletedAt = _dateTimeService.UtcNow;

            // Move from pending to withdrawn
            wallet.PendingBalance -= payout.Amount;
            wallet.TotalWithdrawals += payout.Amount;

            _unitOfWork.Payouts.Update(payout);
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // Notify tradie (outside transaction - best effort)
            if (payout.Wallet?.TradieProfile != null)
            {
                await _notificationService.CreateNotificationAsync(
                    payout.Wallet.TradieProfile.UserId,
                    NotificationType.PaymentReleased,
                    "Withdrawal Complete",
                    $"Your withdrawal of {payout.NetAmount:C} has been processed.",
                    payout.Id,
                    "Payout",
                    cancellationToken);
            }

            return Result.Success(MapToPayoutDto(payout));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<PayoutDto>> FailPayoutAsync(
        Guid payoutId,
        string failureReason,
        CancellationToken cancellationToken = default)
    {
        var payout = await _unitOfWork.Payouts.GetWithTransactionsAsync(payoutId, cancellationToken);
        if (payout == null)
            return Result.Failure<PayoutDto>("Payout not found.");

        if (payout.Status == WithdrawalStatus.Failed)
            return Result.Success(MapToPayoutDto(payout)); // Idempotent

        if (payout.Status == WithdrawalStatus.Completed)
            return Result.Failure<PayoutDto>("Cannot fail a completed payout.");

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock on wallet
            var wallet = await _unitOfWork.Wallets.GetForUpdateAsync(payout.WalletId, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>("Wallet not found.");
            }

            // Create reversal transaction
            var reversalRef = $"REV-{payout.Id}-{DateTime.UtcNow.Ticks}";
            var reversal = new Transaction
            {
                ReferenceNumber = reversalRef,
                Type = TransactionType.Reversal,
                Amount = payout.Amount,
                Currency = "ZAR",
                Description = $"Withdrawal reversal - {failureReason}",
                WalletId = wallet.Id,
                PayoutId = payout.Id,
                BalanceAfter = wallet.AvailableBalance + payout.Amount
            };

            payout.Status = WithdrawalStatus.Failed;
            payout.FailedAt = _dateTimeService.UtcNow;
            payout.FailureReason = failureReason;

            // Restore wallet balance
            wallet.PendingBalance -= payout.Amount;
            wallet.AvailableBalance += payout.Amount;

            await _unitOfWork.Transactions.AddAsync(reversal, cancellationToken);
            _unitOfWork.Payouts.Update(payout);
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // Notify tradie (outside transaction - best effort)
            if (payout.Wallet?.TradieProfile != null)
            {
                await _notificationService.CreateNotificationAsync(
                    payout.Wallet.TradieProfile.UserId,
                    NotificationType.JobStatusChanged,
                    "Withdrawal Failed",
                    $"Your withdrawal of {payout.Amount:C} failed: {failureReason}. The funds have been returned to your wallet.",
                    payout.Id,
                    "Payout",
                    cancellationToken);
            }

            return Result.Success(MapToPayoutDto(payout));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<PayoutDto>> CancelWithdrawalAsync(
        Guid userId,
        Guid payoutId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _unitOfWork.TradieProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<PayoutDto>("Tradie profile not found.");

        var payout = await _unitOfWork.Payouts.GetWithTransactionsAsync(payoutId, cancellationToken);
        if (payout == null)
            return Result.Failure<PayoutDto>("Payout not found.");

        // Verify ownership
        if (payout.Wallet.TradieProfileId != tradieProfile.Id)
            return Result.Failure<PayoutDto>("You can only cancel your own withdrawals.");

        if (payout.Status != WithdrawalStatus.Pending && payout.Status != WithdrawalStatus.AwaitingApproval)
            return Result.Failure<PayoutDto>("Only pending withdrawals can be cancelled.");

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock on wallet
            var wallet = await _unitOfWork.Wallets.GetForUpdateAsync(payout.WalletId, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<PayoutDto>("Wallet not found.");
            }

            // Create reversal transaction
            var reversalRef = $"CANCEL-{payout.Id}-{DateTime.UtcNow.Ticks}";
            var reversal = new Transaction
            {
                ReferenceNumber = reversalRef,
                Type = TransactionType.Reversal,
                Amount = payout.Amount,
                Currency = "ZAR",
                Description = "Withdrawal cancelled by user",
                WalletId = wallet.Id,
                PayoutId = payout.Id,
                BalanceAfter = wallet.AvailableBalance + payout.Amount
            };

            payout.Status = WithdrawalStatus.Cancelled;

            // Restore wallet balance
            wallet.PendingBalance -= payout.Amount;
            wallet.AvailableBalance += payout.Amount;

            await _unitOfWork.Transactions.AddAsync(reversal, cancellationToken);
            _unitOfWork.Payouts.Update(payout);
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success(MapToPayoutDto(payout));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<bool>> HasSufficientBalanceAsync(
        Guid walletId,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        var wallet = await _unitOfWork.Wallets.GetByIdAsync(walletId, cancellationToken);
        if (wallet == null)
            return Result.Failure<bool>("Wallet not found.");

        return Result.Success(wallet.AvailableBalance >= amount);
    }

    #region Private Methods

    private async Task ProcessPayoutWithProviderAsync(
        Payout payout,
        WithdrawalRequest request,
        CancellationToken cancellationToken)
    {
        payout.Status = WithdrawalStatus.Processing;
        payout.ProcessedAt = _dateTimeService.UtcNow;

        var payoutResult = await _paymentProvider.ProcessPayoutAsync(
            new PayoutRequest(
                IdempotencyKey: request.IdempotencyKey,
                Amount: payout.NetAmount,
                Currency: "ZAR",
                Method: request.Method,
                BankName: request.BankName,
                BankAccountNumber: request.BankAccountNumber,
                BankBranchCode: request.BankBranchCode,
                BankAccountHolderName: request.BankAccountHolderName,
                EWalletNumber: request.EWalletNumber,
                Description: payout.Description ?? "Withdrawal",
                Metadata: new Dictionary<string, string>
                {
                    ["payoutId"] = payout.Id.ToString()
                }),
            cancellationToken);

        if (payoutResult.IsSuccess)
        {
            payout.ExternalReference = payoutResult.Value!.ExternalReference;
        }

        _unitOfWork.Payouts.Update(payout);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static Result ValidateWithdrawalRequest(WithdrawalRequest request)
    {
        switch (request.Method)
        {
            case WithdrawalMethod.BankEft:
            case WithdrawalMethod.InstantEft:
                if (string.IsNullOrWhiteSpace(request.BankName))
                    return Result.Failure("Bank name is required for bank transfers.");
                if (string.IsNullOrWhiteSpace(request.BankAccountNumber))
                    return Result.Failure("Bank account number is required for bank transfers.");
                if (string.IsNullOrWhiteSpace(request.BankBranchCode))
                    return Result.Failure("Bank branch code is required for bank transfers.");
                if (string.IsNullOrWhiteSpace(request.BankAccountHolderName))
                    return Result.Failure("Account holder name is required for bank transfers.");
                break;

            case WithdrawalMethod.EWallet:
                if (string.IsNullOrWhiteSpace(request.EWalletNumber))
                    return Result.Failure("eWallet number is required for eWallet withdrawals.");
                break;
        }

        return Result.Success();
    }

    private static string GenerateReferenceNumber(string idempotencyKey, string prefix)
    {
        return $"{prefix}-{idempotencyKey}";
    }

    private static WalletDto MapToDto(Wallet wallet) => new(
        wallet.Id,
        wallet.TradieProfileId,
        wallet.AvailableBalance,
        wallet.PendingBalance,
        wallet.TotalEarnings,
        wallet.TotalWithdrawals,
        wallet.TotalSubcontractorPayouts,
        wallet.IsFrozen,
        wallet.FreezeReason,
        wallet.CreatedAt);

    private static WalletTransactionDto MapToTransactionDto(Transaction t) => new(
        t.Id,
        t.ReferenceNumber,
        t.Type,
        t.Amount,
        t.Description,
        t.BalanceAfter,
        t.ExternalReference,
        t.CreatedAt);

    private static PayoutDto MapToPayoutDto(Payout p) => new(
        p.Id,
        p.WalletId,
        p.Amount,
        p.FeeAmount,
        p.NetAmount,
        p.Method,
        p.Status,
        p.BankName,
        p.BankAccountNumber,
        p.EWalletNumber,
        p.ExternalReference,
        p.Description,
        p.FailureReason,
        p.CreatedAt,
        p.ApprovedAt,
        p.ProcessedAt,
        p.CompletedAt,
        p.FailedAt);

    private static PayoutSummaryDto MapToPayoutSummaryDto(Payout p) => new(
        p.Id,
        p.Amount,
        p.NetAmount,
        p.Method,
        p.Status,
        p.CreatedAt,
        p.CompletedAt);

    #endregion
}
