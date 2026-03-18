using Fixt.Application.Common;
using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Fixt.Persistence;

namespace Fixt.Persistence.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;
    private readonly IClientProfileRepository _clientProfileRepository;
    private readonly INotificationService _notificationService;
    private readonly IDateTimeService _dateTimeService;
    private readonly FixtDbContext _dbContext;

    public JobService(
        IJobRepository jobRepository,
        IClientProfileRepository clientProfileRepository,
        INotificationService notificationService,
        IDateTimeService dateTimeService,
        FixtDbContext dbContext)
    {
        _jobRepository = jobRepository;
        _clientProfileRepository = clientProfileRepository;
        _notificationService = notificationService;
        _dateTimeService = dateTimeService;
        _dbContext = dbContext;
    }

    public async Task<Result<JobDto>> CreateJobAsync(
        Guid userId,
        CreateJobRequest request,
        CancellationToken cancellationToken = default)
    {
        // Get client profile, auto-create if missing (for users who registered before auto-creation was added)
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
        {
            var user = await _dbContext.DomainUsers.FindAsync(new object[] { userId }, cancellationToken);
            if (user == null)
                return Result.Failure<JobDto>("User not found.");

            clientProfile = new ClientProfile { UserId = userId, User = user };
            await _dbContext.Set<ClientProfile>().AddAsync(clientProfile, cancellationToken);
            await _dbContext.SaveChangesAsync(cancellationToken);
        }

        var job = new Job
        {
            ClientProfileId = clientProfile.Id,
            Title = request.Title,
            Description = request.Description,
            Category = request.Category,
            Address = request.Address,
            City = request.City,
            Province = request.Province,
            PostalCode = request.PostalCode,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            GooglePlaceId = request.GooglePlaceId,
            BudgetMin = request.BudgetMin,
            BudgetMax = request.BudgetMax,
            PreferredStartDate = request.PreferredStartDate,
            Urgency = request.Urgency,
            Status = JobStatus.Draft
        };

        await _jobRepository.AddAsync(job, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(job, clientProfile.User.FullName));
    }

    public async Task<Result<JobDto>> GetJobByIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<JobDto>("Job not found.");

        return Result.Success(MapToDto(job, job.ClientProfile.User.FullName));
    }

    public async Task<Result<JobDto>> UpdateJobAsync(
        Guid userId,
        Guid jobId,
        UpdateJobRequest request,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<JobDto>("Client profile not found.");

        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<JobDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<JobDto>("You can only update your own jobs.");

        if (job.Status != JobStatus.Draft)
            return Result.Failure<JobDto>("Only draft jobs can be updated.");

        job.Title = request.Title;
        job.Description = request.Description;
        job.Category = request.Category;
        job.Address = request.Address;
        job.City = request.City;
        job.Province = request.Province;
        job.PostalCode = request.PostalCode;
        job.Latitude = request.Latitude;
        job.Longitude = request.Longitude;
        job.GooglePlaceId = request.GooglePlaceId;
        job.BudgetMin = request.BudgetMin;
        job.BudgetMax = request.BudgetMax;
        job.PreferredStartDate = request.PreferredStartDate;
        job.Urgency = request.Urgency;

        _jobRepository.Update(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(job, clientProfile.User.FullName));
    }

    public async Task<Result<JobDto>> PublishJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<JobDto>("Client profile not found.");

        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<JobDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<JobDto>("You can only publish your own jobs.");

        if (job.Status != JobStatus.Draft)
            return Result.Failure<JobDto>("Only draft jobs can be published.");

        // Update status
        job.Status = JobStatus.Open;
        job.PublishedAt = _dateTimeService.UtcNow;

        _jobRepository.Update(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        // Notify matching tradies
        await _notificationService.NotifyMatchingTradiesAsync(job, cancellationToken);

        return Result.Success(MapToDto(job, clientProfile.User.FullName));
    }

    public async Task<Result<JobDto>> CancelJobAsync(
        Guid userId,
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<JobDto>("Client profile not found.");

        var job = await _jobRepository.GetFullDetailsAsync(jobId, cancellationToken);
        if (job == null)
            return Result.Failure<JobDto>("Job not found.");

        if (job.ClientProfileId != clientProfile.Id)
            return Result.Failure<JobDto>("You can only cancel your own jobs.");

        if (job.Status != JobStatus.Draft && job.Status != JobStatus.Open)
            return Result.Failure<JobDto>("Only draft or open jobs can be cancelled.");

        job.Status = JobStatus.Cancelled;
        job.CancelledAt = _dateTimeService.UtcNow;

        _jobRepository.Update(job);
        await _dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToDto(job, clientProfile.User.FullName));
    }

    public async Task<Result<IReadOnlyList<JobSummaryDto>>> GetClientJobsAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        var clientProfile = await _clientProfileRepository.GetByUserIdAsync(userId, cancellationToken);
        if (clientProfile == null)
            return Result.Failure<IReadOnlyList<JobSummaryDto>>("Client profile not found.");

        var jobs = await _jobRepository.GetByClientIdAsync(clientProfile.Id, cancellationToken);
        var dtos = jobs.Select(MapToSummaryDto).ToList();

        return Result.Success<IReadOnlyList<JobSummaryDto>>(dtos);
    }

    public async Task<Result<PagedResult<JobSummaryDto>>> SearchJobsAsync(
        string? category,
        string? location,
        int page = 1,
        int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        // Only show published (Open) jobs in public search
        var result = await _jobRepository.SearchAsync(
            category,
            location,
            JobStatus.Open,
            page,
            pageSize,
            cancellationToken);

        var dtos = result.Items.Select(MapToSummaryDto).ToList();

        return Result.Success(new PagedResult<JobSummaryDto>(
            dtos,
            result.TotalCount,
            result.Page,
            result.PageSize));
    }

    #region Mapping Helpers

    private static JobDto MapToDto(Job job, string clientName) => new(
        job.Id,
        job.ClientProfileId,
        clientName,
        job.Title,
        job.Description,
        job.Category,
        job.Address,
        job.City,
        job.Province,
        job.PostalCode,
        job.Latitude,
        job.Longitude,
        job.GooglePlaceId,
        job.BudgetMin,
        job.BudgetMax,
        job.PreferredStartDate,
        job.Urgency,
        job.Status,
        job.PublishedAt,
        job.CreatedAt,
        job.Quotes?.Count ?? 0,
        job.AcceptedQuoteId);

    private static JobSummaryDto MapToSummaryDto(Job job) => new(
        job.Id,
        job.Title,
        job.Category,
        job.City,
        job.Province,
        job.BudgetMin,
        job.BudgetMax,
        job.Status,
        job.PublishedAt,
        job.Quotes?.Count ?? 0);

    #endregion
}
