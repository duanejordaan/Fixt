using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing milestone lifecycle within jobs.
/// Handles status transitions, evidence submission, approval/rejection,
/// and partial escrow releases on approval.
/// </summary>
public interface IMilestoneService
{
    /// <summary>
    /// Get all milestones for a job, ordered by sequence.
    /// Accessible to job client and accepted tradie.
    /// </summary>
    Task<Result<IReadOnlyList<MilestoneDetailDto>>> GetMilestonesByJobIdAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a single milestone by ID with authorization check.
    /// </summary>
    Task<Result<MilestoneDetailDto>> GetMilestoneByIdAsync(
        Guid userId,
        Guid milestoneId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get progress summary across all milestones for a job.
    /// </summary>
    Task<Result<MilestoneProgressDto>> GetMilestoneProgressAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tradie marks a milestone as started.
    /// Validates sequential ordering: previous milestone must be Approved or Released.
    /// </summary>
    Task<Result<MilestoneDetailDto>> StartMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Tradie submits a milestone for client review with evidence.
    /// Sets a 7-day auto-approval deadline.
    /// </summary>
    Task<Result<MilestoneDetailDto>> SubmitMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        SubmitMilestoneRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Client approves a milestone, triggering partial escrow release to tradie wallet.
    /// This is a financial operation with row-level locking, ledger entries, and idempotency.
    /// </summary>
    Task<Result<MilestoneDetailDto>> ApproveMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        ApproveMilestoneRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Client rejects a milestone with a reason. Tradie can re-submit.
    /// </summary>
    Task<Result<MilestoneDetailDto>> RejectMilestoneAsync(
        Guid userId,
        Guid milestoneId,
        RejectMilestoneRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Process all milestones past their 7-day auto-approval deadline.
    /// Called by a background job/scheduler.
    /// </summary>
    Task<Result<int>> ProcessAutoApprovalsAsync(
        CancellationToken cancellationToken = default);
}
