using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/escrow")]
public class AdminEscrowController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AdminEscrowController> _logger;

    public AdminEscrowController(IUnitOfWork unitOfWork, ILogger<AdminEscrowController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminEscrowListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetEscrowAccounts(
        [FromQuery] bool? isOpen = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allEscrows = await _unitOfWork.EscrowAccounts.GetAllAsync(cancellationToken);
        var query = allEscrows.AsEnumerable();

        if (isOpen == true)
            query = query.Where(e => !e.IsClosed);
        else if (isOpen == false)
            query = query.Where(e => e.IsClosed);

        var escrows = query.OrderByDescending(e => e.CreatedAt).ToList();
        var dtos = new List<AdminEscrowListDto>();

        foreach (var escrow in escrows)
        {
            var job = await _unitOfWork.Jobs.GetByIdAsync(escrow.JobId, cancellationToken);
            dtos.Add(new AdminEscrowListDto(
                Id: escrow.Id,
                JobId: escrow.JobId,
                JobTitle: job?.Title ?? "Unknown",
                TotalAmount: escrow.TotalAmount,
                FundedAmount: escrow.FundedAmount,
                HeldAmount: escrow.HeldAmount,
                ReleasedAmount: escrow.ReleasedAmount,
                RefundedAmount: escrow.RefundedAmount,
                IsFullyFunded: escrow.IsFullyFunded,
                IsClosed: escrow.IsClosed,
                CreatedAt: escrow.CreatedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminEscrowListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminEscrowDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetEscrowDetail(Guid id, CancellationToken cancellationToken)
    {
        var escrow = await _unitOfWork.EscrowAccounts.GetByIdAsync(id, cancellationToken);
        if (escrow == null)
            return NotFound(new { message = "Escrow account not found" });

        var job = await _unitOfWork.Jobs.GetByIdAsync(escrow.JobId, cancellationToken);
        var transactions = await _unitOfWork.Transactions.GetByEscrowIdAsync(escrow.Id, cancellationToken);

        var txDtos = transactions.Select(t => new EscrowTransactionDto(
            Id: t.Id,
            ReferenceNumber: t.ReferenceNumber,
            Type: t.Type,
            Amount: t.Amount,
            Description: t.Description,
            CreatedAt: t.CreatedAt)).ToList();

        var detail = new AdminEscrowDetailDto(
            Id: escrow.Id,
            JobId: escrow.JobId,
            JobTitle: job?.Title ?? "Unknown",
            TotalAmount: escrow.TotalAmount,
            FundedAmount: escrow.FundedAmount,
            HeldAmount: escrow.HeldAmount,
            ReleasedAmount: escrow.ReleasedAmount,
            RefundedAmount: escrow.RefundedAmount,
            IsFullyFunded: escrow.IsFullyFunded,
            IsClosed: escrow.IsClosed,
            FullyFundedAt: escrow.FullyFundedAt,
            ClosedAt: escrow.ClosedAt,
            CreatedAt: escrow.CreatedAt,
            Transactions: txDtos);

        return Ok(detail);
    }
}
