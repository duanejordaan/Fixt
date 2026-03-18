using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/jobs")]
public class AdminJobsController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminJobsController> _logger;

    public AdminJobsController(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ILogger<AdminJobsController> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminJobListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetJobs(
        [FromQuery] string? status = null,
        [FromQuery] string? search = null,
        [FromQuery] string? category = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allJobs = await _unitOfWork.Jobs.GetAllAsync(cancellationToken);
        var query = allJobs.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<JobStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(j => j.Status == parsedStatus);
        }

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(j => j.Category.Contains(category, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(j =>
                j.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                j.Description.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var jobs = query.OrderByDescending(j => j.CreatedAt).ToList();
        var dtos = new List<AdminJobListDto>();

        foreach (var job in jobs)
        {
            var clientProfile = await _unitOfWork.ClientProfiles.GetByIdAsync(job.ClientProfileId, cancellationToken);
            var clientUser = clientProfile != null
                ? await _unitOfWork.Users.GetByIdAsync(clientProfile.UserId, cancellationToken)
                : null;

            string? tradieName = null;
            if (job.AcceptedQuoteId.HasValue)
            {
                var quote = await _unitOfWork.Quotes.GetByIdAsync(job.AcceptedQuoteId.Value, cancellationToken);
                if (quote != null)
                {
                    var tradieProfile = await _unitOfWork.TradieProfiles.GetByIdAsync(quote.TradieProfileId, cancellationToken);
                    tradieName = tradieProfile?.BusinessName;
                }
            }

            var quoteCount = await _unitOfWork.Quotes.CountAsync(
                q => q.JobId == job.Id, cancellationToken);

            dtos.Add(new AdminJobListDto(
                Id: job.Id,
                Title: job.Title,
                ClientName: clientUser?.FullName ?? "Unknown",
                TradieName: tradieName,
                Category: job.Category,
                City: job.City,
                Province: job.Province,
                Status: job.Status,
                BudgetMin: job.BudgetMin,
                BudgetMax: job.BudgetMax,
                QuoteCount: quoteCount,
                CreatedAt: job.CreatedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminJobListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminJobDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetJob(Guid id, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.Jobs.GetByIdAsync(id, cancellationToken);
        if (job == null)
            return NotFound(new { message = "Job not found" });

        var clientProfile = await _unitOfWork.ClientProfiles.GetByIdAsync(job.ClientProfileId, cancellationToken);
        var clientUser = clientProfile != null
            ? await _unitOfWork.Users.GetByIdAsync(clientProfile.UserId, cancellationToken)
            : null;

        var quoteCount = await _unitOfWork.Quotes.CountAsync(q => q.JobId == job.Id, cancellationToken);

        var hasEscrow = await _unitOfWork.EscrowAccounts.ExistsAsync(
            e => e.JobId == job.Id, cancellationToken);
        var hasDispute = await _unitOfWork.Disputes.ExistsAsync(
            d => d.JobId == job.Id, cancellationToken);

        var detail = new AdminJobDetailDto(
            Id: job.Id,
            Title: job.Title,
            Description: job.Description,
            ClientName: clientUser?.FullName ?? "Unknown",
            ClientProfileId: job.ClientProfileId,
            Category: job.Category,
            Address: job.Address,
            City: job.City,
            Province: job.Province,
            PostalCode: job.PostalCode,
            BudgetMin: job.BudgetMin,
            BudgetMax: job.BudgetMax,
            Urgency: job.Urgency,
            Status: job.Status,
            CreatedAt: job.CreatedAt,
            PublishedAt: job.PublishedAt,
            QuoteCount: quoteCount,
            AcceptedQuoteId: job.AcceptedQuoteId,
            HasEscrow: hasEscrow,
            HasDispute: hasDispute);

        return Ok(detail);
    }

    [HttpPost("{id:guid}/cancel")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ForceCancel(Guid id, CancellationToken cancellationToken)
    {
        var job = await _unitOfWork.Jobs.GetByIdAsync(id, cancellationToken);
        if (job == null)
            return NotFound(new { message = "Job not found" });

        job.Status = JobStatus.Cancelled;
        _unitOfWork.Jobs.Update(job);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Admin {AdminId} force-cancelled job {JobId}",
            _currentUserService.UserId, id);

        return Ok(new { message = "Job cancelled by admin" });
    }
}
