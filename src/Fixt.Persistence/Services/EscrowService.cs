using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Persistence.Services;

/// <summary>
/// Service for managing escrow accounts with ledger-based money model.
/// All financial operations are idempotent and create audit trail.
/// Uses IUnitOfWork for Clean Architecture boundary and explicit transaction control.
/// </summary>
public class EscrowService : IEscrowService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentProvider _paymentProvider;
    private readonly IWalletService _walletService;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;

    public EscrowService(
        IUnitOfWork unitOfWork,
        IPaymentProvider paymentProvider,
        IWalletService walletService,
        INotificationService notificationService,
        IDateTimeService dateTimeService)
    {
        _unitOfWork = unitOfWork;
        _paymentProvider = paymentProvider;
        _walletService = walletService;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
    }

    public async Task<Result<EscrowDto>> CreateEscrowAccountAsync(
        Guid jobId,
        decimal totalAmount,
        CancellationToken cancellationToken = default)
    {
        // Check if escrow already exists
        var existing = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
        if (existing != null)
            return Result.Success(MapToDto(existing));

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<EscrowDto>("Job not found.");

        var escrow = new EscrowAccount
        {
            JobId = jobId,
            TotalAmount = totalAmount,
            FundedAmount = 0,
            ReleasedAmount = 0,
            RefundedAmount = 0,
            HeldAmount = 0
        };

        await _unitOfWork.EscrowAccounts.AddAsync(escrow, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(escrow, job.Title));
    }

    public async Task<Result<EscrowDto>> GetEscrowByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
        if (escrow == null)
            return Result.Failure<EscrowDto>("Escrow account not found for this job.");

        return Result.Success(MapToDto(escrow));
    }

    public async Task<Result<EscrowDto>> GetEscrowWithTransactionsAsync(
        Guid escrowId,
        CancellationToken cancellationToken = default)
    {
        var escrow = await _unitOfWork.EscrowAccounts.GetWithTransactionsAsync(escrowId, cancellationToken);
        if (escrow == null)
            return Result.Failure<EscrowDto>("Escrow account not found.");

        return Result.Success(MapToDto(escrow));
    }

    public async Task<Result<IReadOnlyList<EscrowTransactionDto>>> GetEscrowTransactionsAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
        if (escrow == null)
            return Result.Failure<IReadOnlyList<EscrowTransactionDto>>("Escrow account not found.");

        var transactions = await _unitOfWork.Transactions.GetByEscrowIdAsync(escrow.Id, cancellationToken);
        var dtos = transactions.Select(MapToTransactionDto).ToList();

        return Result.Success<IReadOnlyList<EscrowTransactionDto>>(dtos);
    }

    public async Task<Result<FundEscrowResponse>> InitiateFundingAsync(
        Guid userId,
        Guid jobId,
        FundEscrowRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate client ownership
        var clientProfile = await _unitOfWork.ClientProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<FundEscrowResponse>("Client profile not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<FundEscrowResponse>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<FundEscrowResponse>("You can only fund escrow for your own jobs.");

        if (job.Status != JobStatus.Accepted)
            return Result.Failure<FundEscrowResponse>("Job must be in Accepted status to fund escrow.");

        var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
        if (escrow == null)
            return Result.Failure<FundEscrowResponse>("Escrow account not found. Please accept a quote first.");

        if (escrow.IsFullyFunded)
            return Result.Failure<FundEscrowResponse>("Escrow is already fully funded.");

        // Check idempotency - if this request was already made, return the same result
        var referenceNumber = GenerateReferenceNumber(request.IdempotencyKey, "FUND");
        var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
        if (existingTransaction != null)
        {
            // Return idempotent response
            return Result.Success(new FundEscrowResponse(
                escrow.Id,
                existingTransaction.ExternalReference ?? "",
                null,
                "pending"));
        }

        // Calculate amount to fund
        var amountToFund = escrow.TotalAmount - escrow.FundedAmount;

        // Initiate payment with provider
        var paymentResult = await _paymentProvider.InitiatePaymentAsync(
            new PaymentInitiationRequest(
                IdempotencyKey: request.IdempotencyKey,
                Amount: amountToFund,
                Currency: "ZAR",
                Description: $"Escrow funding for job: {job.Title}",
                ReturnUrl: null, // Would be configured per environment
                WebhookUrl: null,
                Metadata: new Dictionary<string, string>
                {
                    ["jobId"] = jobId.ToString(),
                    ["escrowId"] = escrow.Id.ToString(),
                    ["referenceNumber"] = referenceNumber
                }),
            cancellationToken);

        if (paymentResult.IsFailure)
            return Result.Failure<FundEscrowResponse>($"Payment initiation failed: {paymentResult.Error}");

        return Result.Success(new FundEscrowResponse(
            escrow.Id,
            paymentResult.Value!.ExternalReference,
            paymentResult.Value.RedirectUrl,
            paymentResult.Value.Status));
    }

    public async Task<Result<EscrowDto>> ConfirmFundingAsync(
        Guid jobId,
        string externalReference,
        decimal amount,
        CancellationToken cancellationToken = default)
    {
        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock to prevent concurrent modifications
            var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdForUpdateAsync(jobId, cancellationToken);
            if (escrow == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<EscrowDto>("Escrow account not found.");
            }

            // Generate reference for idempotency
            var referenceNumber = GenerateReferenceNumber(externalReference, "DEPOSIT");

            // Check idempotency
            var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
            if (existingTransaction != null)
            {
                // Already processed - return current state
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                var currentEscrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
                return Result.Success(MapToDto(currentEscrow!));
            }

            // Create ledger transaction
            var transaction = new Transaction
            {
                ReferenceNumber = referenceNumber,
                Type = TransactionType.EscrowDeposit,
                Amount = amount,
                Currency = "ZAR",
                Description = $"Escrow funding - {amount:C}",
                EscrowAccountId = escrow.Id,
                ExternalReference = externalReference,
                BalanceAfter = escrow.HeldAmount + amount
            };

            // Update escrow balances
            escrow.FundedAmount += amount;
            escrow.HeldAmount += amount;

            if (escrow.IsFullyFunded)
            {
                escrow.FullyFundedAt = _dateTimeService.UtcNow;

                // Update job status to InProgress
                var job = await _unitOfWork.Jobs.GetByIdAsync(jobId, cancellationToken);
                if (job != null && job.Status == JobStatus.Accepted)
                {
                    job.Status = JobStatus.InProgress;
                    _unitOfWork.Jobs.Update(job);

                    // Notify tradie that escrow is funded and work can begin
                    if (job.AcceptedQuote != null)
                    {
                        await _notificationService.CreateNotificationAsync(
                            job.AcceptedQuote.TradieProfile.UserId,
                            NotificationType.JobStatusChanged,
                            "Escrow Funded - Work Can Begin",
                            $"The client has funded the escrow for '{job.Title}'. You can now start work.",
                            job.Id,
                            "Job",
                            cancellationToken);
                    }
                }
            }

            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            _unitOfWork.EscrowAccounts.Update(escrow);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            return Result.Success(MapToDto(escrow));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<ReleaseEscrowResponse>> ReleaseToWalletAsync(
        Guid userId,
        Guid jobId,
        ReleaseEscrowRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate client ownership
        var clientProfile = await _unitOfWork.ClientProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<ReleaseEscrowResponse>("Client profile not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<ReleaseEscrowResponse>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<ReleaseEscrowResponse>("You can only release escrow for your own jobs.");

        if (job.Status != JobStatus.InProgress && job.Status != JobStatus.PendingCompletion)
            return Result.Failure<ReleaseEscrowResponse>("Job must be in progress to release escrow.");

        if (job.AcceptedQuote == null)
            return Result.Failure<ReleaseEscrowResponse>("No accepted quote found for this job.");

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock
            var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdForUpdateAsync(jobId, cancellationToken);
            if (escrow == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<ReleaseEscrowResponse>("Escrow account not found.");
            }

            if (escrow.HeldAmount <= 0)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<ReleaseEscrowResponse>("No funds available to release.");
            }

            // Determine amount to release
            var amountToRelease = request.Amount ?? escrow.HeldAmount;
            if (amountToRelease > escrow.HeldAmount)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<ReleaseEscrowResponse>($"Cannot release {amountToRelease:C}. Only {escrow.HeldAmount:C} is held.");
            }

            // Check idempotency
            var referenceNumber = GenerateReferenceNumber(request.IdempotencyKey, "RELEASE");
            var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
            if (existingTransaction != null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Success(new ReleaseEscrowResponse(
                    escrow.Id,
                    existingTransaction.Id,
                    existingTransaction.Amount,
                    escrow.HeldAmount));
            }

            // Get or create tradie wallet
            var tradieProfile = job.AcceptedQuote.TradieProfile;
            var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
            if (wallet == null)
            {
                // Create wallet if not exists
                wallet = new Wallet { TradieProfileId = tradieProfile.Id };
                await _unitOfWork.Wallets.AddAsync(wallet, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            // Use row-level lock on wallet
            wallet = await _unitOfWork.Wallets.GetForUpdateAsync(wallet.Id, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<ReleaseEscrowResponse>("Wallet not found.");
            }

            if (wallet.IsFrozen)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<ReleaseEscrowResponse>("Tradie wallet is frozen. Cannot release funds.");
            }

            // Create escrow release transaction
            var escrowTransaction = new Transaction
            {
                ReferenceNumber = referenceNumber,
                Type = TransactionType.EscrowRelease,
                Amount = amountToRelease,
                Currency = "ZAR",
                Description = $"Release to tradie wallet - {job.Title}",
                EscrowAccountId = escrow.Id,
                WalletId = wallet.Id,
                BalanceAfter = escrow.HeldAmount - amountToRelease
            };

            // Update escrow balances
            escrow.ReleasedAmount += amountToRelease;
            escrow.HeldAmount -= amountToRelease;

            // Update wallet balances
            wallet.AvailableBalance += amountToRelease;
            wallet.TotalEarnings += amountToRelease;

            // Check if escrow is now closed
            if (escrow.IsClosed)
            {
                escrow.ClosedAt = _dateTimeService.UtcNow;

                // Update job to completed
                job.Status = JobStatus.Completed;
                job.CompletedAt = _dateTimeService.UtcNow;
                _unitOfWork.Jobs.Update(job);
            }

            await _unitOfWork.Transactions.AddAsync(escrowTransaction, cancellationToken);
            _unitOfWork.EscrowAccounts.Update(escrow);
            _unitOfWork.Wallets.Update(wallet);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // Notify tradie (outside transaction - best effort)
            await _notificationService.CreateNotificationAsync(
                tradieProfile.UserId,
                NotificationType.PaymentReleased,
                "Payment Released!",
                $"The client has released {amountToRelease:C} to your wallet for '{job.Title}'.",
                wallet.Id,
                "Wallet",
                cancellationToken);

            return Result.Success(new ReleaseEscrowResponse(
                escrow.Id,
                escrowTransaction.Id,
                amountToRelease,
                escrow.HeldAmount));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<EscrowDto>> RefundToClientAsync(
        Guid userId,
        Guid jobId,
        RefundEscrowRequest request,
        CancellationToken cancellationToken = default)
    {
        // Validate client ownership (or admin)
        var clientProfile = await _unitOfWork.ClientProfiles.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<EscrowDto>("Client profile not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<EscrowDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<EscrowDto>("You can only refund escrow for your own jobs.");

        // Wrap in explicit transaction for financial integrity
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Use row-level lock
            var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdForUpdateAsync(jobId, cancellationToken);
            if (escrow == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<EscrowDto>("Escrow account not found.");
            }

            if (escrow.HeldAmount <= 0)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<EscrowDto>("No funds available to refund.");
            }

            var amountToRefund = request.Amount ?? escrow.HeldAmount;
            if (amountToRefund > escrow.HeldAmount)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<EscrowDto>($"Cannot refund {amountToRefund:C}. Only {escrow.HeldAmount:C} is held.");
            }

            // Check idempotency
            var referenceNumber = GenerateReferenceNumber(request.IdempotencyKey, "REFUND");
            var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
            if (existingTransaction != null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                var currentEscrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
                return Result.Success(MapToDto(currentEscrow!));
            }

            // Create refund transaction
            var transaction = new Transaction
            {
                ReferenceNumber = referenceNumber,
                Type = TransactionType.EscrowRefund,
                Amount = amountToRefund,
                Currency = "ZAR",
                Description = request.Reason ?? $"Escrow refund - {job.Title}",
                EscrowAccountId = escrow.Id,
                BalanceAfter = escrow.HeldAmount - amountToRefund
            };

            // Update escrow balances
            escrow.RefundedAmount += amountToRefund;
            escrow.HeldAmount -= amountToRefund;

            if (escrow.IsClosed)
            {
                escrow.ClosedAt = _dateTimeService.UtcNow;
            }

            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            _unitOfWork.EscrowAccounts.Update(escrow);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // TODO: Initiate actual refund via payment provider

            return Result.Success(MapToDto(escrow));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    public async Task<Result<bool>> IsFullyFundedAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdAsync(jobId, cancellationToken);
        if (escrow == null)
            return Result.Failure<bool>("Escrow account not found.");

        return Result.Success(escrow.IsFullyFunded);
    }

    #region Private Methods

    private static string GenerateReferenceNumber(string idempotencyKey, string prefix)
    {
        // Create a deterministic reference from the idempotency key
        return $"{prefix}-{idempotencyKey}";
    }

    private static EscrowDto MapToDto(EscrowAccount escrow, string? jobTitle = null) => new(
        escrow.Id,
        escrow.JobId,
        jobTitle ?? escrow.Job?.Title ?? "Unknown",
        escrow.TotalAmount,
        escrow.FundedAmount,
        escrow.HeldAmount,
        escrow.ReleasedAmount,
        escrow.RefundedAmount,
        escrow.IsFullyFunded,
        escrow.IsClosed,
        escrow.FullyFundedAt,
        escrow.ClosedAt,
        escrow.CreatedAt);

    private static EscrowTransactionDto MapToTransactionDto(Transaction t) => new(
        t.Id,
        t.ReferenceNumber,
        t.Type,
        t.Amount,
        t.Description,
        t.BalanceAfter,
        t.CreatedAt);

    #endregion
}
