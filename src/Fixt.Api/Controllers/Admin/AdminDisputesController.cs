using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/disputes")]
public class AdminDisputesController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminDisputesController> _logger;

    public AdminDisputesController(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ILogger<AdminDisputesController> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminDisputeListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDisputes(
        [FromQuery] string? status = null,
        [FromQuery] bool? unassignedOnly = null,
        [FromQuery] Guid? assignedToAdminId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allDisputes = await _unitOfWork.Disputes.GetAllAsync(cancellationToken);
        var query = allDisputes.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<DisputeStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(d => d.Status == parsedStatus);
        }

        if (unassignedOnly == true)
            query = query.Where(d => d.AssignedToAdminId == null);

        if (assignedToAdminId.HasValue)
            query = query.Where(d => d.AssignedToAdminId == assignedToAdminId.Value);

        var disputes = query.OrderByDescending(d => d.CreatedAt).ToList();
        var dtos = new List<AdminDisputeListDto>();

        foreach (var dispute in disputes)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(dispute.JobId, cancellationToken);
            var raisedBy = await _unitOfWork.Users.GetByIdAsync(dispute.RaisedByUserId, cancellationToken);
            string? adminName = null;
            if (dispute.AssignedToAdminId.HasValue)
            {
                var admin = await _unitOfWork.Users.GetByIdAsync(dispute.AssignedToAdminId.Value, cancellationToken);
                adminName = admin?.FullName;
            }

            dtos.Add(new AdminDisputeListDto(
                Id: dispute.Id,
                JobId: dispute.JobId,
                JobTitle: job?.Title ?? "Unknown",
                RaisedByName: raisedBy?.FullName ?? "Unknown",
                Category: dispute.Category,
                Status: dispute.Status,
                AssignedToAdminId: dispute.AssignedToAdminId,
                AssignedToAdminName: adminName,
                CreatedAt: dispute.CreatedAt,
                AssignedAt: dispute.AssignedAt,
                ResolvedAt: dispute.ResolvedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminDisputeListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminDisputeDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetDispute(Guid id, CancellationToken cancellationToken)
    {
        var dispute = await _unitOfWork.Disputes.GetByIdAsync(id, cancellationToken);
        if (dispute == null)
            return NotFound(new { message = "Dispute not found" });

        var job = await _unitOfWork.Jobs.GetByIdAsync(dispute.JobId, cancellationToken);
        var raisedBy = await _unitOfWork.Users.GetByIdAsync(dispute.RaisedByUserId, cancellationToken);
        string? adminName = null;
        if (dispute.AssignedToAdminId.HasValue)
        {
            var admin = await _unitOfWork.Users.GetByIdAsync(dispute.AssignedToAdminId.Value, cancellationToken);
            adminName = admin?.FullName;
        }

        var detail = new AdminDisputeDetailDto(
            Id: dispute.Id,
            JobId: dispute.JobId,
            JobTitle: job?.Title ?? "Unknown",
            RaisedByUserId: dispute.RaisedByUserId,
            RaisedByName: raisedBy?.FullName ?? "Unknown",
            Category: dispute.Category,
            Description: dispute.Description,
            DesiredResolution: dispute.DesiredResolution,
            EvidenceUrls: dispute.EvidenceUrls,
            Status: dispute.Status,
            AssignedToAdminId: dispute.AssignedToAdminId,
            AssignedToAdminName: adminName,
            AssignedAt: dispute.AssignedAt,
            ResolvedAt: dispute.ResolvedAt,
            Resolution: dispute.Resolution,
            ResolutionNotes: dispute.ResolutionNotes,
            CreatedAt: dispute.CreatedAt);

        return Ok(detail);
    }

    [HttpPost("{id:guid}/assign")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignDispute(
        Guid id,
        [FromBody] AssignDisputeRequest request,
        CancellationToken cancellationToken)
    {
        var dispute = await _unitOfWork.Disputes.GetByIdAsync(id, cancellationToken);
        if (dispute == null)
            return NotFound(new { message = "Dispute not found" });

        dispute.AssignedToAdminId = request.AdminId;
        dispute.AssignedAt = DateTime.UtcNow;
        dispute.Status = DisputeStatus.UnderReview;
        _unitOfWork.Disputes.Update(dispute);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Dispute {DisputeId} assigned to admin {AdminId}",
            id, request.AdminId);

        return Ok(new { message = "Dispute assigned successfully" });
    }

    [HttpPost("{id:guid}/resolve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ResolveDispute(
        Guid id,
        [FromBody] ResolveDisputeRequest request,
        CancellationToken cancellationToken)
    {
        var dispute = await _unitOfWork.Disputes.GetByIdAsync(id, cancellationToken);
        if (dispute == null)
            return NotFound(new { message = "Dispute not found" });

        dispute.Status = DisputeStatus.Resolved;
        dispute.Resolution = request.Resolution;
        dispute.ResolutionNotes = request.ResolutionNotes;
        dispute.ResolvedAt = DateTime.UtcNow;
        _unitOfWork.Disputes.Update(dispute);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin {AdminId} resolved dispute {DisputeId}: {Resolution}",
            _currentUserService.UserId, id, request.Resolution);

        return Ok(new { message = "Dispute resolved successfully" });
    }
}
