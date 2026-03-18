using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence;

namespace Fixt.Persistence.Services;

public class QuoteService : IQuoteService
{
    private readonly IQuoteRepository _quoteRepository;
    private readonly IJobRepository _jobRepository;
    private readonly ITradieProfileRepository _tradieProfileRepository;
    private readonly IClientProfileRepository _clientProfileRepository;
    private readonly IEscrowAccountRepository _escrowAccountRepository;
    private readonly IMilestoneRepository _milestoneRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;
    private readonly FixtDbContext _dbContext;

    public QuoteService(
        IQuoteRepository quoteRepository,
        IJobRepository jobRepository,
        ITradieProfileRepository tradieProfileRepository,
        IClientProfileRepository clientProfileRepository,
        IEscrowAccountRepository escrowAccountRepository,
        IMilestoneRepository milestoneRepository,
        INotificationService notificationService,
        IDateTimeService dateTimeService,
        FixtDbContext dbContext)
    {
        _quoteRepository = quoteRepository;
        _jobRepository = jobRepository;
        _tradieProfileRepository = tradieProfileRepository;
        _clientProfileRepository = clientProfileRepository;
        _escrowAccountRepository = escrowAccountRepository;
        _milestoneRepository = milestoneRepository;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
        _dbContext = dbContext;
    }

    public async Task<Result<QuoteDto>> SubmitQuoteAsync(
        Guid userId,
        Guid jobId,
        CreateQuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        // Get tradie profile
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<QuoteDto>("Tradie profile not found. Please create a profile first.");

        // Check if tradie is verified
        if (tradieProfile.VerificationStatus != VerificationStatus.Verified)
            return Result.Failure<QuoteDto>("Only verified tradies can submit quotes.");

        // Get job
        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<QuoteDto>("Job not found.");

        // Check job is open
        if (job.Status != JobStatus.Open)
            return Result.Failure<QuoteDto>("Can only submit quotes for open jobs.");

        // Check if already quoted
        var alreadyQuoted = await _quoteRepository.HasTradieQuotedAsync(jobId, tradieProfile.Id, cancellationToken);
        if (alreadyQuoted)
            return Result.Failure<QuoteDto>("You have already submitted a quote for this job.");

        var quote = new Quote
        {
            JobId = jobId,
            TradieProfileId = tradieProfile.Id,
            Amount = request.Amount,
            Description = request.Description,
            EstimatedDuration = request.EstimatedDuration,
            ProposedStartDate = request.ProposedStartDate,
            ValidUntil = request.ValidUntil,
            TermsAndConditions = request.TermsAndConditions,
            Status = QuoteStatus.Pending
        };

        // Persist proposed milestones if included in the quote
        if (request.ProposedMilestones != null)
        {
            foreach (var ms in request.ProposedMilestones)
            {
                quote.ProposedMilestones.Add(new Milestone
                {
                    JobId = jobId,
                    Order = ms.Order,
                    Title = ms.Title,
                    Description = ms.Description,
                    Amount = ms.Amount,
                    DueDate = ms.DueDate,
                    Status = MilestoneStatus.Pending
                });
            }
        }

        await _quoteRepository.AddAsync(quote, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify client about new quote
        await _notificationService.CreateNotificationAsync(
            job.ClientProfile.UserId,
            NotificationType.QuoteReceived,
            "New Quote Received",
            $"{tradieProfile.BusinessName} submitted a quote for your job: {job.Title}",
            quote.Id,
            "Quote",
            cancellationToken);

        return Result.Success(MapToDto(quote, tradieProfile, job.Title));
    }

    public async Task<Result<QuoteDto>> GetQuoteByIdAsync(
        Guid quoteId,
        CancellationToken cancellationToken = default)
    {
        var quote = await _quoteRepository.GetWithMilestonesAsync(quoteId, cancellationToken);
        if (quote == null)
            return Result.Failure<QuoteDto>("Quote not found.");

        return Result.Success(MapToDto(quote, quote.TradieProfile, quote.Job.Title));
    }

    public async Task<Result<IReadOnlyList<QuoteSummaryDto>>> GetQuotesForJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<IReadOnlyList<QuoteSummaryDto>>("Job not found.");

        // Check if user is the job owner (client)
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        var isOwner = clientProfile != null && job.ClientProfileId == clientProfile.Id;

        // Check if user is a tradie who submitted a quote
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        
        var quotes = await _quoteRepository.GetByJobIdAsync(jobId, cancellationToken);

        IReadOnlyList<QuoteSummaryDto> result;
        
        if (isOwner)
        {
            // Client sees all quotes
            result = quotes.Select(MapToSummaryDto).ToList();
        }
        else if (tradieProfile != null)
        {
            // Tradie sees only their own quote
            result = quotes
                .Where(q => q.TradieProfileId == tradieProfile.Id)
                .Select(MapToSummaryDto)
                .ToList();
        }
        else
        {
            result = new List<QuoteSummaryDto>();
        }

        return Result.Success(result);
    }

    public async Task<Result<QuoteDto>> UpdateQuoteAsync(
        Guid userId,
        Guid quoteId,
        UpdateQuoteRequest request,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<QuoteDto>("Tradie profile not found.");

        var quote = await _quoteRepository.GetWithMilestonesAsync(quoteId, cancellationToken);
        if (quote == null)
            return Result.Failure<QuoteDto>("Quote not found.");

        if (quote.TradieProfileId != tradieProfile.Id)
            return Result.Failure<QuoteDto>("You can only update your own quotes.");

        if (quote.Status != QuoteStatus.Pending)
            return Result.Failure<QuoteDto>("Only pending quotes can be updated.");

        quote.Amount = request.Amount;
        quote.Description = request.Description;
        quote.EstimatedDuration = request.EstimatedDuration;
        quote.ProposedStartDate = request.ProposedStartDate;
        quote.ValidUntil = request.ValidUntil;
        quote.TermsAndConditions = request.TermsAndConditions;

        _quoteRepository.Update(quote);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(quote, tradieProfile, quote.Job.Title));
    }

    public async Task<Result<QuoteDto>> WithdrawQuoteAsync(
        Guid userId,
        Guid quoteId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<QuoteDto>("Tradie profile not found.");

        var quote = await _quoteRepository.GetWithMilestonesAsync(quoteId, cancellationToken);
        if (quote == null)
            return Result.Failure<QuoteDto>("Quote not found.");

        if (quote.TradieProfileId != tradieProfile.Id)
            return Result.Failure<QuoteDto>("You can only withdraw your own quotes.");

        if (quote.Status != QuoteStatus.Pending)
            return Result.Failure<QuoteDto>("Only pending quotes can be withdrawn.");

        quote.Status = QuoteStatus.Withdrawn;
        quote.WithdrawnAt = _dateTimeService.UtcNow;

        _quoteRepository.Update(quote);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(quote, tradieProfile, quote.Job.Title));
    }

    public async Task<Result<QuoteDto>> AcceptQuoteAsync(
        Guid userId,
        Guid quoteId,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<QuoteDto>("Client profile not found.");

        var quote = await _quoteRepository.GetWithMilestonesAsync(quoteId, cancellationToken);
        if (quote == null)
            return Result.Failure<QuoteDto>("Quote not found.");

        var job = await _jobRepository.GetFullDetailsAsync(quote.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<QuoteDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<QuoteDto>("You can only accept quotes for your own jobs.");

        if (quote.Status != QuoteStatus.Pending)
            return Result.Failure<QuoteDto>("Only pending quotes can be accepted.");

        if (job.Status != JobStatus.Open)
            return Result.Failure<QuoteDto>("Can only accept quotes for open jobs.");

        // Accept the quote
        quote.Status = QuoteStatus.Accepted;
        quote.AcceptedAt = _dateTimeService.UtcNow;

        // Update job status and link accepted quote
        job.Status = JobStatus.Accepted;
        job.AcceptedQuoteId = quote.Id;
        job.AcceptedAt = _dateTimeService.UtcNow;

        // Expire other pending quotes for this job
        var otherQuotes = await _quoteRepository.GetByJobIdAsync(job.Id, cancellationToken);
        foreach (var otherQuote in otherQuotes.Where(q => q.Id != quoteId && q.Status == QuoteStatus.Pending))
        {
            otherQuote.Status = QuoteStatus.Expired;
        }

        // Delete milestones from expired/rejected quotes so only the accepted quote's milestones remain
        var allJobMilestones = await _milestoneRepository.GetByJobIdAsync(job.Id, cancellationToken);
        foreach (var orphanMilestone in allJobMilestones.Where(m => m.QuoteId != null && m.QuoteId != quoteId))
        {
            _milestoneRepository.Remove(orphanMilestone);
        }

        // If the accepted quote has no proposed milestones, create a single default milestone
        if (quote.ProposedMilestones == null || !quote.ProposedMilestones.Any())
        {
            var defaultMilestone = new Milestone
            {
                JobId = job.Id,
                QuoteId = quote.Id,
                Order = 1,
                Title = "Complete Job",
                Description = $"Complete all work for: {job.Title}",
                Amount = quote.Amount,
                Status = MilestoneStatus.Pending
            };
            await _milestoneRepository.AddAsync(defaultMilestone, cancellationToken);
        }

        // Create escrow account for the job
        var escrowAccount = new EscrowAccount
        {
            JobId = job.Id,
            TotalAmount = quote.Amount,
            FundedAmount = 0,
            ReleasedAmount = 0,
            RefundedAmount = 0,
            HeldAmount = 0
        };
        await _escrowAccountRepository.AddAsync(escrowAccount, cancellationToken);

        _quoteRepository.Update(quote);
        _jobRepository.Update(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify tradie
        await _notificationService.CreateNotificationAsync(
            quote.TradieProfile.UserId,
            NotificationType.QuoteAccepted,
            "Quote Accepted!",
            $"Your quote for '{job.Title}' has been accepted! The client can now fund the escrow.",
            quote.Id,
            "Quote",
            cancellationToken);

        return Result.Success(MapToDto(quote, quote.TradieProfile, job.Title));
    }

    public async Task<Result<QuoteDto>> RejectQuoteAsync(
        Guid userId,
        Guid quoteId,
        string? reason,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<QuoteDto>("Client profile not found.");

        var quote = await _quoteRepository.GetWithMilestonesAsync(quoteId, cancellationToken);
        if (quote == null)
            return Result.Failure<QuoteDto>("Quote not found.");

        var job = await _jobRepository.GetFullDetailsAsync(quote.JobId, cancellationToken);
        if (job == null)
            return Result.Failure<QuoteDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<QuoteDto>("You can only reject quotes for your own jobs.");

        if (quote.Status != QuoteStatus.Pending)
            return Result.Failure<QuoteDto>("Only pending quotes can be rejected.");

        quote.Status = QuoteStatus.Rejected;
        quote.RejectedAt = _dateTimeService.UtcNow;
        quote.RejectionReason = reason;

        _quoteRepository.Update(quote);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify tradie
        await _notificationService.CreateNotificationAsync(
            quote.TradieProfile.UserId,
            NotificationType.QuoteRejected,
            "Quote Rejected",
            $"Your quote for '{job.Title}' was not accepted.",
            quote.Id,
            "Quote",
            cancellationToken);

        return Result.Success(MapToDto(quote, quote.TradieProfile, job.Title));
    }

    public async Task<Result<IReadOnlyList<QuoteSummaryDto>>> GetTradieQuotesAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var tradieProfile = await _tradieProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (tradieProfile == null)
            return Result.Failure<IReadOnlyList<QuoteSummaryDto>>("Tradie profile not found.");

        var quotes = await _quoteRepository.GetByTradieIdAsync(tradieProfile.Id, cancellationToken);
        var dtos = quotes.Select(MapToSummaryDto).ToList();

        return Result.Success<IReadOnlyList<QuoteSummaryDto>>(dtos);
    }

    #region Mapping Helpers

    private static QuoteDto MapToDto(Quote quote, TradieProfile tradie, string jobTitle) => new(
        quote.Id,
        quote.JobId,
        jobTitle,
        quote.TradieProfileId,
        tradie.BusinessName,
        tradie.AverageRating,
        tradie.TotalReviews,
        quote.Amount,
        quote.Description,
        quote.EstimatedDuration,
        quote.ProposedStartDate,
        quote.ValidUntil,
        quote.TermsAndConditions,
        quote.Status,
        quote.CreatedAt,
        quote.ProposedMilestones?.Select(m => new MilestoneDto(
            m.Id,
            m.Order,
            m.Title,
            m.Description,
            m.Amount,
            m.Status,
            m.DueDate)));

    private static QuoteSummaryDto MapToSummaryDto(Quote quote) => new(
        quote.Id,
        quote.TradieProfileId,
        quote.TradieProfile?.BusinessName ?? "Unknown",
        quote.TradieProfile?.AverageRating ?? 0,
        quote.Amount,
        quote.EstimatedDuration,
        quote.Status,
        quote.CreatedAt);

    #endregion
}
