using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Application.Interfaces.Services;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/withdrawals")]
public class AdminWithdrawalsController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ICurrentUserService _currentUserService;
    private readonly ILogger<AdminWithdrawalsController> _logger;

    public AdminWithdrawalsController(
        IUnitOfWork unitOfWork,
        ICurrentUserService currentUserService,
        ILogger<AdminWithdrawalsController> logger)
    {
        _unitOfWork = unitOfWork;
        _currentUserService = currentUserService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(AdminPagedResult<AdminWithdrawalListDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetWithdrawals(
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var allPayouts = await _unitOfWork.Payouts.GetAllAsync(cancellationToken);
        var query = allPayouts.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(status) &&
            Enum.TryParse<WithdrawalStatus>(status, true, out var parsedStatus))
        {
            query = query.Where(p => p.Status == parsedStatus);
        }

        var payouts = query.OrderByDescending(p => p.CreatedAt).ToList();
        var dtos = new List<AdminWithdrawalListDto>();

        foreach (var payout in payouts)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(payout.WalletId, cancellationToken);
            var tradieName = "Unknown";
            if (wallet != null)
            {
                var tradieProfile = await _unitOfWork.TradieProfiles.GetByIdAsync(wallet.TradieProfileId, cancellationToken);
                tradieName = tradieProfile?.BusinessName ?? "Unknown";
            }

            dtos.Add(new AdminWithdrawalListDto(
                Id: payout.Id,
                WalletId: payout.WalletId,
                TradieName: tradieName,
                Amount: payout.Amount,
                FeeAmount: payout.FeeAmount,
                NetAmount: payout.NetAmount,
                Method: payout.Method,
                Status: payout.Status,
                CreatedAt: payout.CreatedAt,
                ApprovedAt: payout.ApprovedAt,
                CompletedAt: payout.CompletedAt));
        }

        var totalCount = dtos.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = dtos.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return Ok(new AdminPagedResult<AdminWithdrawalListDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(AdminWithdrawalDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetWithdrawalDetail(Guid id, CancellationToken cancellationToken)
    {
        var payout = await _unitOfWork.Payouts.GetByIdAsync(id, cancellationToken);
        if (payout == null)
            return NotFound(new { message = "Withdrawal not found" });

        var wallet = await _unitOfWork.Wallets.GetByIdAsync(payout.WalletId, cancellationToken);
        var tradieName = "Unknown";
        if (wallet != null)
        {
            var tradieProfile = await _unitOfWork.TradieProfiles.GetByIdAsync(wallet.TradieProfileId, cancellationToken);
            tradieName = tradieProfile?.BusinessName ?? "Unknown";
        }

        var detail = new AdminWithdrawalDetailDto(
            Id: payout.Id,
            WalletId: payout.WalletId,
            TradieName: tradieName,
            WalletBalance: wallet?.AvailableBalance ?? 0,
            Amount: payout.Amount,
            FeeAmount: payout.FeeAmount,
            NetAmount: payout.NetAmount,
            Method: payout.Method,
            Status: payout.Status,
            BankName: payout.BankName,
            BankAccountNumber: payout.BankAccountNumber,
            EWalletNumber: payout.EWalletNumber,
            ExternalReference: payout.ExternalReference,
            Description: payout.Description,
            FailureReason: payout.FailureReason,
            CreatedAt: payout.CreatedAt,
            ApprovedAt: payout.ApprovedAt,
            ProcessedAt: payout.ProcessedAt,
            CompletedAt: payout.CompletedAt,
            FailedAt: payout.FailedAt);

        return Ok(detail);
    }

    [HttpPost("{id:guid}/approve")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ApproveWithdrawal(Guid id, CancellationToken cancellationToken)
    {
        var payout = await _unitOfWork.Payouts.GetByIdAsync(id, cancellationToken);
        if (payout == null)
            return NotFound(new { message = "Withdrawal not found" });

        if (payout.Status != WithdrawalStatus.Pending && payout.Status != WithdrawalStatus.AwaitingApproval)
            return BadRequest(new { message = $"Cannot approve withdrawal with status {payout.Status}" });

        payout.Status = WithdrawalStatus.Processing;
        payout.ApprovedAt = DateTime.UtcNow;
        payout.ApprovedBy = _currentUserService.UserId;
        _unitOfWork.Payouts.Update(payout);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Admin {AdminId} approved withdrawal {PayoutId} for R{Amount}",
            _currentUserService.UserId, id, payout.Amount);

        return Ok(new { message = "Withdrawal approved" });
    }

    [HttpPost("{id:guid}/reject")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RejectWithdrawal(
        Guid id,
        [FromBody] RejectWithdrawalRequest request,
        CancellationToken cancellationToken)
    {
        var payout = await _unitOfWork.Payouts.GetByIdAsync(id, cancellationToken);
        if (payout == null)
            return NotFound(new { message = "Withdrawal not found" });

        if (payout.Status != WithdrawalStatus.Pending && payout.Status != WithdrawalStatus.AwaitingApproval)
            return BadRequest(new { message = $"Cannot reject withdrawal with status {payout.Status}" });

        payout.Status = WithdrawalStatus.Rejected;
        payout.FailureReason = request.Reason;
        payout.FailedAt = DateTime.UtcNow;
        _unitOfWork.Payouts.Update(payout);

        // Refund amount back to wallet
        var wallet = await _unitOfWork.Wallets.GetByIdAsync(payout.WalletId, cancellationToken);
        if (wallet != null)
        {
            wallet.AvailableBalance += payout.Amount;
            wallet.PendingBalance -= payout.Amount;
            _unitOfWork.Wallets.Update(wallet);
        }

        await _unitOfWork.SaveChangesAsync(cancellationToken);

        _logger.LogWarning("Admin {AdminId} rejected withdrawal {PayoutId}: {Reason}",
            _currentUserService.UserId, id, request.Reason);

        return Ok(new { message = "Withdrawal rejected" });
    }
}
