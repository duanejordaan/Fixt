using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing job postings.
/// </summary>
public interface IJobService
{
    /// <summary>
    /// Create a new job (Draft status).
    /// </summary>
    Task<Result<JobDto>> CreateJobAsync(
        Guid userId,
        CreateJobRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get job by ID.
    /// </summary>
    Task<Result<JobDto>> GetJobByIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Update a job (only Draft jobs can be updated).
    /// </summary>
    Task<Result<JobDto>> UpdateJobAsync(
        Guid userId,
        Guid jobId,
        UpdateJobRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Publish a job (Draft -> Open).
    /// Triggers notifications to matching tradies.
    /// </summary>
    Task<Result<JobDto>> PublishJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Cancel a job (Draft/Open -> Cancelled).
    /// </summary>
    Task<Result<JobDto>> CancelJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get jobs for a specific client.
    /// </summary>
    Task<Result<IReadOnlyList<JobSummaryDto>>> GetClientJobsAsync(
        Guid userId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Search/list published jobs (for tradies).
    /// </summary>
    Task<Result<PagedResult<JobSummaryDto>>> SearchJobsAsync(
        string? category,
        string? location,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default);
}
