using Fixt.Application.Common;
using Fixt.Application.DTOs;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing quotes on jobs.
/// </summary>
public interface IQuoteService
{
    /// <summary>
    /// Submit a quote for a job (Tradie only).
    /// </summary>
    Task<Result<QuoteDto>> SubmitQuoteAsync(
        Guid userId,
        Guid jobId,
        CreateQuoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get quote by ID.
    /// </summary>
    Task<Result<QuoteDto>> GetQuoteByIdAsync(
        Guid quoteId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get quotes for a job.
    /// Client sees all quotes; Tradie sees only their own.
    /// </summary>
    Task<Result<IReadOnlyList<QuoteSummaryDto>>> GetQuotesForJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Update a quote (Tradie, own quote, Pending only).
    /// </summary>
    Task<Result<QuoteDto>> UpdateQuoteAsync(
        Guid userId,
        Guid quoteId,
        UpdateQuoteRequest request,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Withdraw a quote (Tradie only).
    /// </summary>
    Task<Result<QuoteDto>> WithdrawQuoteAsync(
        Guid userId,
        Guid quoteId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Accept a quote (Client only).
    /// </summary>
    Task<Result<QuoteDto>> AcceptQuoteAsync(
        Guid userId,
        Guid quoteId,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Reject a quote (Client only).
    /// </summary>
    Task<Result<QuoteDto>> RejectQuoteAsync(
        Guid userId,
        Guid quoteId,
        string? reason,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Get tradie's submitted quotes.
    /// </summary>
    Task<Result<IReadOnlyList<QuoteSummaryDto>>> GetTradieQuotesAsync(
        Guid userId,
        CancellationToken cancellationToken = default);
}

public record UpdateQuoteRequest(
    decimal Amount,
    string Description,
    string? EstimatedDuration,
    DateTime? ProposedStartDate,
    DateTime? ValidUntil,
    string? TermsAndConditions);
