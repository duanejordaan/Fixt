using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/tradies")]
public class AdminTradiesController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminTradiesController> _logger;

    public AdminTradiesController(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ILogger<AdminTradiesController> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminTradieListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTradies(
        [FromQuery] string? verificationStatus = null,
        [FromQuery] string? search = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allTradies = await _unitOfWork.TradieProfiles.GetAllAsync(cancellationToken);
        var query = allTradies.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(verificationStatus) &&
            Enum.TryParse<VerificationStatus>(verificationStatus, true, out var status))
        {
            query = query.Where(t => t.VerificationStatus == status);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(t =>
                t.BusinessName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                t.PrimaryTrade.Contains(search, StringComparison.OrdinalIgnoreCase));
        }

        var tradies = query.OrderByDescending(t => t.CreatedAt).ToList();
        var dtos = new List<AdminTradieListDto>();

        foreach (var tradie in tradies)
        {
            var user = await _unitOfWork.Users.GetByIdAsync(tradie.UserId, cancellationToken);
            dtos.Add(new AdminTradieListDto(
                Id: tradie.Id,
                UserId: tradie.UserId,
                UserName: user?.FullName ?? "Unknown",
                UserEmail: user?.Email ?? "Unknown",
                BusinessName: tradie.BusinessName,
                PrimaryTrade: tradie.PrimaryTrade,
                AdditionalTrades: tradie.AdditionalTrades,
                YearsExperience: tradie.YearsExperience,
                VerificationStatus: tradie.VerificationStatus,
                KycStatus: tradie.KycStatus,
                AverageRating: tradie.AverageRating,
                TotalReviews: tradie.TotalReviews,
                CompletedJobs: tradie.CompletedJobs,
                CreatedAt: tradie.CreatedAt,
                VerifiedAt: tradie.VerifiedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminTradieListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminTradieListDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTradie(Guid id, CancellationToken cancellationToken)
    {
        var tradie = await _unitOfWork.TradieProfiles.GetByIdAsync(id, cancellationToken);
        if (tradie == null)
            return NotFound(new { message = "Tradie profile not found" });

        var user = await _unitOfWork.Users.GetByIdAsync(tradie.UserId, cancellationToken);

        var dto = new AdminTradieListDto(
            Id: tradie.Id,
            UserId: tradie.UserId,
            UserName: user?.FullName ?? "Unknown",
            UserEmail: user?.Email ?? "Unknown",
            BusinessName: tradie.BusinessName,
            PrimaryTrade: tradie.PrimaryTrade,
            AdditionalTrades: tradie.AdditionalTrades,
            YearsExperience: tradie.YearsExperience,
            VerificationStatus: tradie.VerificationStatus,
            KycStatus: tradie.KycStatus,
            AverageRating: tradie.AverageRating,
            TotalReviews: tradie.TotalReviews,
            CompletedJobs: tradie.CompletedJobs,
            CreatedAt: tradie.CreatedAt,
            VerifiedAt: tradie.VerifiedAt);

        return Ok(dto);
    }

    [HttpPost("{id:guid}/verify")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> VerifyTradie(
        Guid id,
        [FromBody] VerifyTradieRequest request,
        CancellationToken cancellationToken)
    {
        var tradie = await _unitOfWork.TradieProfiles.GetByIdAsync(id, cancellationToken);
        if (tradie == null)
            return NotFound(new { message = "Tradie profile not found" });

        tradie.VerificationStatus = VerificationStatus.Verified;
        tradie.VerifiedAt = DateTime.UtcNow;
        tradie.VerifiedBy = _currentUserService.UserId;
        _unitOfWork.TradieProfiles.Update(tradie);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin {AdminId} verified tradie {TradieId}",
            _currentUserService.UserId, id);

        return Ok(new { message = "Tradie verified successfully" });
    }

    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RejectTradie(
        Guid id,
        [FromBody] RejectTradieRequest request,
        CancellationToken cancellationToken)
    {
        var tradie = await _unitOfWork.TradieProfiles.GetByIdAsync(id, cancellationToken);
        if (tradie == null)
            return NotFound(new { message = "Tradie profile not found" });

        tradie.VerificationStatus = VerificationStatus.Rejected;
        _unitOfWork.TradieProfiles.Update(tradie);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Admin {AdminId} rejected tradie {TradieId}: {Reason}",
            _currentUserService.UserId, id, request.Reason);

        return Ok(new { message = "Tradie verification rejected" });
    }
}
