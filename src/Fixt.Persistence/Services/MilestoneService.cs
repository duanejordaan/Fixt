using System.Text.Json;
using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.Extensions.Logging;

namespace Fixt.Persistence.Services;

/// <summary>
/// Service for managing milestone lifecycle within jobs.
/// Approval triggers partial escrow release with row-level locking,
/// ledger entries, and idempotency (same financial safety patterns as EscrowService).
/// Milestones submitted for review have a 7-day auto-approval deadline.
/// </summary>
public class MilestoneService : IMilestoneService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;
    private readonly ILogger<MilestoneService> _logger;

    /// <summary>
    /// Number of days the client has to approve or reject a submitted milestone
    /// before it is automatically approved.
    /// </summary>
    private const int AutoApprovalDays = 7;

    public MilestoneService(
        IUnitOfWork unitOfWork,
        INotificationService notificationService,
        IDateTimeService dateTimeService,
        ILogger<MilestoneService> logger)
    {
        _unitOfWork = unitOfWork;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
        _logger = logger;
    }

    public async Task<Result<IReadOnlyList<MilestoneDetailDto>>> GetMilestonesByJobIdAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<IReadOnlyList<MilestoneDetailDto>>("Job not found.");

        var authResult = AuthorizeJobAccess(job, userId);
        if (authResult.IsFailure)
            return Result.Failure<IReadOnlyList<MilestoneDetailDto>>(authResult.Error!);

        var milestones = await _unitOfWork.Milestones.GetByJobIdAsync(jobId, cancellationToken);
        var dtos = milestones.Select(m => MapToDetailDto(m, job.Title)).ToList();

        return Result.Success<IReadOnlyList<MilestoneDetailDto>>(dtos);
    }

    public async Task<Result<MilestoneDetailDto>> GetMilestoneByIdAsync(
        Guid userId,
        Guid milestoneId,
        CancellationToken cancellationToken = default)
    {
        var milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
        if (milestone == null)
            return Result.Failure<MilestoneDetailDto>("Milestone not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(milestone.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneDetailDto>("Job not found.");

        var authResult = AuthorizeJobAccess(job, userId);
        if (authResult.IsFailure)
            return Result.Failure<MilestoneDetailDto>(authResult.Error!);

        return Result.Success(MapToDetailDto(milestone, job.Title));
    }

    public async Task<Result<MilestoneProgressDto>> GetMilestoneProgressAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneProgressDto>("Job not found.");

        var authResult = AuthorizeJobAccess(job, userId);
        if (authResult.IsFailure)
            return Result.Failure<MilestoneProgressDto>(authResult.Error!);

        var milestones = await _unitOfWork.Milestones.GetByJobIdAsync(jobId, cancellationToken);

        var progress = new MilestoneProgressDto(
            JobId: jobId,
            TotalMilestones: milestones.Count,
            PendingCount: milestones.Count(m => m.Status == MilestoneStatus.Pending),
            InProgressCount: milestones.Count(m => m.Status == MilestoneStatus.InProgress),
            SubmittedCount: milestones.Count(m => m.Status == MilestoneStatus.SubmittedForReview),
            ApprovedCount: milestones.Count(m => m.Status == MilestoneStatus.Approved),
            ReleasedCount: milestones.Count(m => m.Status == MilestoneStatus.Released),
            RejectedCount: milestones.Count(m => m.Status == MilestoneStatus.Rejected),
            TotalAmount: milestones.Sum(m => m.Amount),
            ReleasedAmount: milestones.Where(m => m.Status == MilestoneStatus.Released || m.Status == MilestoneStatus.Approved)
                .Sum(m => m.Amount),
            PendingAmount: milestones.Where(m => m.Status != MilestoneStatus.Released && m.Status != MilestoneStatus.Approved)
                .Sum(m => m.Amount),
            AllCompleted: milestones.All(m => m.Status == MilestoneStatus.Approved || m.Status == MilestoneStatus.Released));

        return Result.Success(progress);
    }

    public async Task<Result<MilestoneDetailDto>> StartMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        CancellationToken cancellationToken = default)
    {
        var milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
        if (milestone == null)
            return Result.Failure<MilestoneDetailDto>("Milestone not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(milestone.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneDetailDto>("Job not found.");

        // Only the accepted tradie can start milestones
        var tradieAuthResult = AuthorizeTradieAction(job, userId);
        if (tradieAuthResult.IsFailure)
            return Result.Failure<MilestoneDetailDto>(tradieAuthResult.Error!);

        if (job.Status != JobStatus.InProgress)
            return Result.Failure<MilestoneDetailDto>("Job must be in progress to start milestones.");

        if (milestone.Status != MilestoneStatus.Pending)
            return Result.Failure<MilestoneDetailDto>($"Milestone must be in Pending status to start. Current status: {milestone.Status}.");

        // Enforce sequential ordering: previous milestone must be Approved or Released
        if (milestone.Order > 1)
        {
            var allMilestones = await _unitOfWork.Milestones.GetByJobIdAsync(milestone.JobId, cancellationToken);
            var previousMilestone = allMilestones.FirstOrDefault(m => m.Order == milestone.Order - 1);
            if (previousMilestone != null &&
                previousMilestone.Status != MilestoneStatus.Approved &&
                previousMilestone.Status != MilestoneStatus.Released)
            {
                return Result.Failure<MilestoneDetailDto>(
                    $"Cannot start milestone #{milestone.Order}. Previous milestone \"{previousMilestone.Title}\" must be approved first.");
            }
        }

        milestone.Status = MilestoneStatus.InProgress;
        milestone.StartedAt = _dateTimeService.UtcNow;

        _unitOfWork.Milestones.Update(milestone);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Notify client (best effort)
        await _notificationService.CreateNotificationAsync(
            job.ClientProfile.UserId,
            NotificationType.MilestoneStarted,
            "Milestone Started",
            $"The tradie has started work on milestone \"{milestone.Title}\" for job \"{job.Title}\".",
            milestone.Id,
            "Milestone",
            cancellationToken);

        _logger.LogInformation(
            "Milestone {MilestoneId} started by tradie user {UserId} for job {JobId}",
            milestoneId, userId, job.Id);

        return Result.Success(MapToDetailDto(milestone, job.Title));
    }

    public async Task<Result<MilestoneDetailDto>> SubmitMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        SubmitMilestoneRequest request,
        CancellationToken cancellationToken = default)
    {
        var milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
        if (milestone == null)
            return Result.Failure<MilestoneDetailDto>("Milestone not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(milestone.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneDetailDto>("Job not found.");

        // Only the accepted tradie can submit milestones
        var tradieAuthResult = AuthorizeTradieAction(job, userId);
        if (tradieAuthResult.IsFailure)
            return Result.Failure<MilestoneDetailDto>(tradieAuthResult.Error!);

        // Allow submit from InProgress or Rejected (re-submission after rejection)
        if (milestone.Status != MilestoneStatus.InProgress && milestone.Status != MilestoneStatus.Rejected)
            return Result.Failure<MilestoneDetailDto>(
                $"Milestone must be In Progress or Rejected to submit for review. Current status: {milestone.Status}.");

        var now = _dateTimeService.UtcNow;

        milestone.Status = MilestoneStatus.SubmittedForReview;
        milestone.SubmittedAt = now;
        milestone.CompletionNotes = request.CompletionNotes;
        milestone.EvidenceUrls = request.EvidenceUrls != null && request.EvidenceUrls.Any()
            ? JsonSerializer.Serialize(request.EvidenceUrls)
            : null;
        milestone.RejectionReason = null; // Clear any previous rejection
        milestone.RejectedAt = null;

        // Set 7-day auto-approval deadline
        milestone.AutoApprovalDeadline = now.AddDays(AutoApprovalDays);

        _unitOfWork.Milestones.Update(milestone);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Notify client (best effort)
        await _notificationService.CreateNotificationAsync(
            job.ClientProfile.UserId,
            NotificationType.MilestoneSubmitted,
            "Milestone Submitted for Review",
            $"The tradie has submitted milestone \"{milestone.Title}\" for your review on job \"{job.Title}\". " +
            $"You have {AutoApprovalDays} days to review. If no action is taken, it will be automatically approved on {milestone.AutoApprovalDeadline:d MMM yyyy}.",
            milestone.Id,
            "Milestone",
            cancellationToken);

        _logger.LogInformation(
            "Milestone {MilestoneId} submitted for review by tradie user {UserId}. Auto-approval deadline: {Deadline}",
            milestoneId, userId, milestone.AutoApprovalDeadline);

        return Result.Success(MapToDetailDto(milestone, job.Title));
    }

    public async Task<Result<MilestoneDetailDto>> ApproveMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        ApproveMilestoneRequest request,
        CancellationToken cancellationToken = default)
    {
        return await ApproveMilestoneInternalAsync(
            milestoneId,
            request.IdempotencyKey,
            isAutoApproval: false,
            clientUserId: userId,
            cancellationToken);
    }

    public async Task<Result<MilestoneDetailDto>> RejectMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        RejectMilestoneRequest request,
        CancellationToken cancellationToken = default)
    {
        var milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
        if (milestone == null)
            return Result.Failure<MilestoneDetailDto>("Milestone not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(milestone.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneDetailDto>("Job not found.");

        // Only the job's client can reject milestones
        var clientAuthResult = AuthorizeClientAction(job, userId);
        if (clientAuthResult.IsFailure)
            return Result.Failure<MilestoneDetailDto>(clientAuthResult.Error!);

        if (milestone.Status != MilestoneStatus.SubmittedForReview)
            return Result.Failure<MilestoneDetailDto>(
                $"Milestone must be Submitted for Review to reject. Current status: {milestone.Status}.");

        milestone.Status = MilestoneStatus.Rejected;
        milestone.RejectedAt = _dateTimeService.UtcNow;
        milestone.RejectionReason = request.Reason;
        milestone.AutoApprovalDeadline = null; // Clear deadline on rejection

        _unitOfWork.Milestones.Update(milestone);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        // Notify tradie (best effort)
        if (job.AcceptedQuote != null)
        {
            await _notificationService.CreateNotificationAsync(
                job.AcceptedQuote.TradieProfile.UserId,
                NotificationType.MilestoneRejected,
                "Milestone Rejected",
                $"The client has rejected milestone \"{milestone.Title}\" for job \"{job.Title}\". Reason: {request.Reason}",
                milestone.Id,
                "Milestone",
                cancellationToken);
        }

        _logger.LogInformation(
            "Milestone {MilestoneId} rejected by client user {UserId}. Reason: {Reason}",
            milestoneId, userId, request.Reason);

        return Result.Success(MapToDetailDto(milestone, job.Title));
    }

    public async Task<Result<int>> ProcessAutoApprovalsAsync(
        CancellationToken cancellationToken = default)
    {
        var now = _dateTimeService.UtcNow;

        // Find all milestones that are SubmittedForReview and past their deadline
        var overdueItems = await _unitOfWork.Milestones.FindAsync(
            m => m.Status == MilestoneStatus.SubmittedForReview
                 && m.AutoApprovalDeadline != null
                 && m.AutoApprovalDeadline <= now,
            cancellationToken);

        var approvedCount = 0;

        foreach (var milestone in overdueItems)
        {
            try
            {
                var idempotencyKey = $"auto-{milestone.Id}-{milestone.AutoApprovalDeadline:yyyyMMddHHmmss}";
                var result = await ApproveMilestoneInternalAsync(
                    milestone.Id,
                    idempotencyKey,
                    isAutoApproval: true,
                    clientUserId: null,
                    cancellationToken);

                if (result.IsSuccess)
                {
                    approvedCount++;
                    _logger.LogInformation(
                        "Milestone {MilestoneId} auto-approved after {Days}-day deadline expired",
                        milestone.Id, AutoApprovalDays);
                }
                else
                {
                    _logger.LogWarning(
                        "Failed to auto-approve milestone {MilestoneId}: {Error}",
                        milestone.Id, result.Error);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Exception during auto-approval of milestone {MilestoneId}",
                    milestone.Id);
                // Continue processing remaining milestones
            }
        }

        _logger.LogInformation(
            "Auto-approval processing complete. {ApprovedCount} of {TotalCount} overdue milestones approved",
            approvedCount, overdueItems.Count);

        return Result.Success(approvedCount);
    }

    #region Private Methods

    /// <summary>
    /// Internal approval logic shared by manual client approval and auto-approval.
    /// This is a financial operation: escrow partial release + wallet credit + ledger entry.
    /// </summary>
    private async Task<Result<MilestoneDetailDto>> ApproveMilestoneInternalAsync(
        Guid milestoneId,
        string idempotencyKey,
        bool isAutoApproval,
        Guid? clientUserId,
        CancellationToken cancellationToken)
    {
        var milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
        if (milestone == null)
            return Result.Failure<MilestoneDetailDto>("Milestone not found.");

        var job = await _unitOfWork.Jobs.GetFullDetailsAsync(milestone.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<MilestoneDetailDto>("Job not found.");

        // For manual approval, verify client authorization
        if (!isAutoApproval)
        {
            var clientAuthResult = AuthorizeClientAction(job, clientUserId!.Value);
            if (clientAuthResult.IsFailure)
                return Result.Failure<MilestoneDetailDto>(clientAuthResult.Error!);
        }

        if (milestone.Status != MilestoneStatus.SubmittedForReview)
            return Result.Failure<MilestoneDetailDto>(
                $"Milestone must be Submitted for Review to approve. Current status: {milestone.Status}.");

        if (job.AcceptedQuote == null)
            return Result.Failure<MilestoneDetailDto>("No accepted quote found for this job.");

        // === Financial Operation: Explicit DB Transaction with Row-Level Locking ===
        await _unitOfWork.BeginTransactionAsync(cancellationToken);
        try
        {
            // Check idempotency
            var referenceNumber = $"MSREL-{milestoneId}-{idempotencyKey}";
            var existingTransaction = await _unitOfWork.Transactions.GetByReferenceAsync(referenceNumber, cancellationToken);
            if (existingTransaction != null)
            {
                // Already processed - return current state (idempotent)
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                milestone = await _unitOfWork.Milestones.GetWithTransactionsAsync(milestoneId, cancellationToken);
                return Result.Success(MapToDetailDto(milestone!, job.Title));
            }

            // Row-level lock on escrow
            var escrow = await _unitOfWork.EscrowAccounts.GetByJobIdForUpdateAsync(job.Id, cancellationToken);
            if (escrow == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<MilestoneDetailDto>("Escrow account not found for this job.");
            }

            if (escrow.HeldAmount < milestone.Amount)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<MilestoneDetailDto>(
                    $"Insufficient escrow held amount ({escrow.HeldAmount:C}) for milestone amount ({milestone.Amount:C}).");
            }

            // Row-level lock on wallet
            var tradieProfile = job.AcceptedQuote.TradieProfile;
            var wallet = await _unitOfWork.Wallets.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
            if (wallet == null)
            {
                // Create wallet if it doesn't exist
                wallet = new Wallet { TradieProfileId = tradieProfile.Id };
                await _unitOfWork.Wallets.AddAsync(wallet, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }

            wallet = await _unitOfWork.Wallets.GetForUpdateAsync(wallet.Id, cancellationToken);
            if (wallet == null)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<MilestoneDetailDto>("Wallet not found.");
            }

            if (wallet.IsFrozen)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                return Result.Failure<MilestoneDetailDto>("Tradie wallet is frozen. Cannot release funds.");
            }

            var now = _dateTimeService.UtcNow;

            // Create ledger transaction (immutable)
            var transaction = new Transaction
            {
                ReferenceNumber = referenceNumber,
                Type = TransactionType.EscrowRelease,
                Amount = milestone.Amount,
                Currency = "ZAR",
                Description = isAutoApproval
                    ? $"Auto-approved milestone release: {milestone.Title} - {job.Title}"
                    : $"Milestone release: {milestone.Title} - {job.Title}",
                EscrowAccountId = escrow.Id,
                WalletId = wallet.Id,
                MilestoneId = milestone.Id,
                BalanceAfter = escrow.HeldAmount - milestone.Amount
            };

            // Update escrow balances
            escrow.ReleasedAmount += milestone.Amount;
            escrow.HeldAmount -= milestone.Amount;

            // Update wallet balances
            wallet.AvailableBalance += milestone.Amount;
            wallet.TotalEarnings += milestone.Amount;

            // Update milestone status
            milestone.Status = MilestoneStatus.Approved;
            milestone.ApprovedAt = now;
            milestone.IsAutoApproved = isAutoApproval;
            milestone.AutoApprovalDeadline = null; // Clear deadline
            milestone.ReleasedAt = now;
            milestone.Status = MilestoneStatus.Released;

            // Check if all milestones are now completed
            var allMilestones = await _unitOfWork.Milestones.GetByJobIdAsync(job.Id, cancellationToken);
            var allCompleted = allMilestones.All(m =>
                m.Id == milestoneId || // Current one is being completed
                m.Status == MilestoneStatus.Approved ||
                m.Status == MilestoneStatus.Released);

            if (allCompleted)
            {
                job.Status = JobStatus.PendingCompletion;
                _unitOfWork.Jobs.Update(job);
            }

            // Check if escrow is now closed
            if (escrow.IsClosed)
            {
                escrow.ClosedAt = now;
            }

            await _unitOfWork.Transactions.AddAsync(transaction, cancellationToken);
            _unitOfWork.EscrowAccounts.Update(escrow);
            _unitOfWork.Wallets.Update(wallet);
            _unitOfWork.Milestones.Update(milestone);
            await _unitOfWork.CommitTransactionAsync(cancellationToken);

            // Notify tradie (outside transaction - best effort)
            var notificationType = isAutoApproval
                ? NotificationType.MilestoneAutoApproved
                : NotificationType.MilestoneApproved;
            var notificationTitle = isAutoApproval
                ? "Milestone Auto-Approved"
                : "Milestone Approved!";
            var notificationMessage = isAutoApproval
                ? $"Milestone \"{milestone.Title}\" for job \"{job.Title}\" was automatically approved after {AutoApprovalDays} days. {milestone.Amount:C} has been released to your wallet."
                : $"The client has approved milestone \"{milestone.Title}\" for job \"{job.Title}\". {milestone.Amount:C} has been released to your wallet.";

            await _notificationService.CreateNotificationAsync(
                tradieProfile.UserId,
                notificationType,
                notificationTitle,
                notificationMessage,
                wallet.Id,
                "Wallet",
                cancellationToken);

            // If auto-approved, also notify the client that it happened
            if (isAutoApproval)
            {
                await _notificationService.CreateNotificationAsync(
                    job.ClientProfile.UserId,
                    NotificationType.MilestoneAutoApproved,
                    "Milestone Auto-Approved",
                    $"Milestone \"{milestone.Title}\" for job \"{job.Title}\" was automatically approved because no action was taken within {AutoApprovalDays} days. {milestone.Amount:C} has been released.",
                    milestone.Id,
                    "Milestone",
                    cancellationToken);
            }

            _logger.LogInformation(
                "Milestone {MilestoneId} approved ({ApprovalType}). Released {Amount:C} from escrow {EscrowId} to wallet {WalletId}. Ref: {Reference}",
                milestoneId,
                isAutoApproval ? "auto" : "manual",
                milestone.Amount,
                escrow.Id,
                wallet.Id,
                referenceNumber);

            return Result.Success(MapToDetailDto(milestone, job.Title));
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync(cancellationToken);
            throw;
        }
    }

    /// <summary>
    /// Checks that the user is either the job's client or the accepted tradie.
    /// </summary>
    private static Result AuthorizeJobAccess(Job job, Guid userId)
    {
        var isClient = job.ClientProfile?.UserId == userId;
        var isTradie = job.AcceptedQuote?.TradieProfile?.UserId == userId;

        if (!isClient && !isTradie)
            return Result.Failure("You do not have access to milestones for this job.");

        return Result.Success();
    }

    /// <summary>
    /// Checks that the user is the accepted tradie for this job.
    /// </summary>
    private static Result AuthorizeTradieAction(Job job, Guid userId)
    {
        if (job.AcceptedQuote?.TradieProfile?.UserId != userId)
            return Result.Failure("Only the accepted tradie can perform this action.");

        return Result.Success();
    }

    /// <summary>
    /// Checks that the user is the client who owns this job.
    /// </summary>
    private static Result AuthorizeClientAction(Job job, Guid userId)
    {
        if (job.ClientProfile?.UserId != userId)
            return Result.Failure("Only the job's client can perform this action.");

        return Result.Success();
    }

    private static MilestoneDetailDto MapToDetailDto(Milestone milestone, string jobTitle)
    {
        IReadOnlyList<string>? evidenceUrls = null;
        if (!string.IsNullOrEmpty(milestone.EvidenceUrls))
        {
            try
            {
                evidenceUrls = JsonSerializer.Deserialize<List<string>>(milestone.EvidenceUrls);
            }
            catch
            {
                // If deserialization fails, treat as single URL
                evidenceUrls = new List<string> { milestone.EvidenceUrls };
            }
        }

        return new MilestoneDetailDto(
            Id: milestone.Id,
            JobId: milestone.JobId,
            JobTitle: jobTitle,
            QuoteId: milestone.QuoteId,
            Order: milestone.Order,
            Title: milestone.Title,
            Description: milestone.Description,
            Amount: milestone.Amount,
            Status: milestone.Status,
            DueDate: milestone.DueDate,
            StartedAt: milestone.StartedAt,
            SubmittedAt: milestone.SubmittedAt,
            ApprovedAt: milestone.ApprovedAt,
            RejectedAt: milestone.RejectedAt,
            ReleasedAt: milestone.ReleasedAt,
            AutoApprovalDeadline: milestone.AutoApprovalDeadline,
            IsAutoApproved: milestone.IsAutoApproved,
            CompletionNotes: milestone.CompletionNotes,
            RejectionReason: milestone.RejectionReason,
            EvidenceUrls: evidenceUrls,
            CreatedAt: milestone.CreatedAt);
    }

    #endregion
}
