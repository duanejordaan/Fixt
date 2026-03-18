using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/reviews")]
public class AdminReviewsController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminReviewsController> _logger;

    public AdminReviewsController(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ILogger<AdminReviewsController> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminReviewListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetReviews(
        [FromQuery] bool? isVisible = null,
        [FromQuery] int? minRating = null,
        [FromQuery] int? maxRating = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allReviews = await _unitOfWork.Reviews.GetAllAsync(cancellationToken);
        var query = allReviews.AsEnumerable();

        if (isVisible.HasValue)
            query = query.Where(r => r.IsVisible == isVisible.Value);

        if (minRating.HasValue)
            query = query.Where(r => r.Rating >= minRating.Value);

        if (maxRating.HasValue)
            query = query.Where(r => r.Rating <= maxRating.Value);

        var reviews = query.OrderByDescending(r => r.CreatedAt).ToList();
        var dtos = new List<AdminReviewListDto>();

        foreach (var review in reviews)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(review.JobId, cancellationToken);
            var clientProfile = await _unitOfWork.ClientProfiles.GetByIdAsync(review.ClientProfileId, cancellationToken);
            var clientUser = clientProfile != null
                ? await _unitOfWork.Users.GetByIdAsync(clientProfile.UserId, cancellationToken)
                : null;
            var tradieProfile = await _unitOfWork.TradieProfiles.GetByIdAsync(review.TradieProfileId, cancellationToken);

            dtos.Add(new AdminReviewListDto(
                Id: review.Id,
                JobId: review.JobId,
                JobTitle: job?.Title ?? "Unknown",
                ClientName: clientUser?.FullName ?? "Unknown",
                TradieBusinessName: tradieProfile?.BusinessName ?? "Unknown",
                Rating: review.Rating,
                Comment: review.Comment,
                IsVisible: review.IsVisible,
                CreatedAt: review.CreatedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminReviewListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpPost("{id:guid}/hide")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> HideReview(Guid id, CancellationToken cancellationToken)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(id, cancellationToken);
        if (review == null)
            return NotFound(new { message = "Review not found" });

        review.IsVisible = false;
        _unitOfWork.Reviews.Update(review);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Admin {AdminId} hid review {ReviewId}",
            _currentUserService.UserId, id);

        return Ok(new { message = "Review hidden" });
    }

    [HttpPost("{id:guid}/show")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ShowReview(Guid id, CancellationToken cancellationToken)
    {
        var review = await _unitOfWork.Reviews.GetByIdAsync(id, cancellationToken);
        if (review == null)
            return NotFound(new { message = "Review not found" });

        review.IsVisible = true;
        _unitOfWork.Reviews.Update(review);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin {AdminId} restored review {ReviewId} visibility",
            _currentUserService.UserId, id);

        return Ok(new { message = "Review visible again" });
    }
}
