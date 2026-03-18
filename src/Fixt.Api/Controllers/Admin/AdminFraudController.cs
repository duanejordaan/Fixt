using Fixt.Application.DTOs.Admin;
using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers.Admin;

[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/fraud")]
public class AdminFraudController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AdminFraudController> _logger;

    // Configurable thresholds for fraud detection
    private const decimal HighValueWithdrawalThreshold = 50_000m; // R50,000
    private const decimal HighValueEscrowThreshold = 100_000m;    // R100,000
    private const int RapidTransactionCountThreshold = 10;
    private const int RapidTransactionHoursWindow = 1;
    private const int NewAccountDaysThreshold = 7;

    public AdminFraudController(IUnitOfWork unitOfWork, ILogger<AdminFraudController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    [HttpGet("alerts")]
    [ProducesResponseType(typeof(IReadOnlyList<FraudAlertDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAlerts(CancellationToken cancellationToken)
    {
        var alerts = new List<FraudAlertDto>();
        var now = DateTime.UtcNow;

        // 1. High-value pending withdrawals
        var pendingPayouts = await _unitOfWork.Payouts.FindAsync(
            p => (p.Status == WithdrawalStatus.Pending || p.Status == WithdrawalStatus.AwaitingApproval)
                 && p.Amount >= HighValueWithdrawalThreshold,
            cancellationToken);
        foreach (var payout in pendingPayouts)
        {
            var wallet = await _unitOfWork.Wallets.GetByIdAsync(payout.WalletId, cancellationToken);
            var tradie = wallet != null
                ? await _unitOfWork.TradieProfiles.GetByIdAsync(wallet.TradieProfileId, cancellationToken)
                : null;
            alerts.Add(new FraudAlertDto(
                AlertType: "HighValueWithdrawal",
                Severity: "High",
                Description: $"Withdrawal of R{payout.Amount:N2} pending approval",
                EntityType: "Payout",
                EntityId: payout.Id,
                UserName: tradie?.BusinessName,
                Amount: payout.Amount,
                DetectedAt: payout.CreatedAt));
        }

        // 2. Wallet balance mismatches (reconciliation check)
        var wallets = await _unitOfWork.Wallets.GetAllAsync(cancellationToken);
        foreach (var wallet in wallets)
        {
            var ledgerBalance = await _unitOfWork.Transactions.GetWalletBalanceAsync(wallet.Id, cancellationToken);
            if (wallet.AvailableBalance != ledgerBalance)
            {
                var tradie = await _unitOfWork.TradieProfiles.GetByIdAsync(wallet.TradieProfileId, cancellationToken);
                alerts.Add(new FraudAlertDto(
                    AlertType: "BalanceMismatch",
                    Severity: "Critical",
                    Description: $"Wallet cached balance R{wallet.AvailableBalance:N2} differs from ledger R{ledgerBalance:N2}",
                    EntityType: "Wallet",
                    EntityId: wallet.Id,
                    UserName: tradie?.BusinessName,
                    Amount: Math.Abs(wallet.AvailableBalance - ledgerBalance),
                    DetectedAt: now));
            }
        }

        // 3. New accounts with high-value activity
        var recentUsers = await _unitOfWork.Users.FindAsync(
            u => u.CreatedAt >= now.AddDays(-NewAccountDaysThreshold),
            cancellationToken);
        foreach (var user in recentUsers)
        {
            var tradieProfile = await _unitOfWork.TradieProfiles
                .FirstOrDefaultAsync(t => t.UserId == user.Id, cancellationToken);
            if (tradieProfile != null)
            {
                var userWallet = await _unitOfWork.Wallets
                    .FirstOrDefaultAsync(w => w.TradieProfileId == tradieProfile.Id, cancellationToken);
                if (userWallet != null && userWallet.TotalEarnings >= HighValueEscrowThreshold)
                {
                    alerts.Add(new FraudAlertDto(
                        AlertType: "NewAccountHighActivity",
                        Severity: "Medium",
                        Description: $"New account ({(now - user.CreatedAt).Days}d old) with R{userWallet.TotalEarnings:N2} in earnings",
                        EntityType: "User",
                        EntityId: user.Id,
                        UserName: user.FullName,
                        Amount: userWallet.TotalEarnings,
                        DetectedAt: now));
                }
            }
        }

        // 4. Frozen wallets still receiving transactions
        var frozenWallets = await _unitOfWork.Wallets.FindAsync(w => w.IsFrozen, cancellationToken);
        foreach (var fw in frozenWallets)
        {
            var recentTx = await _unitOfWork.Transactions.GetByWalletIdAsync(fw.Id, cancellationToken);
            var txAfterFreeze = recentTx.Where(t => fw.FrozenAt.HasValue && t.CreatedAt > fw.FrozenAt.Value).ToList();
            if (txAfterFreeze.Count > 0)
            {
                var tradie = await _unitOfWork.TradieProfiles.GetByIdAsync(fw.TradieProfileId, cancellationToken);
                alerts.Add(new FraudAlertDto(
                    AlertType: "FrozenWalletActivity",
                    Severity: "High",
                    Description: $"Frozen wallet has {txAfterFreeze.Count} transaction(s) after freeze",
                    EntityType: "Wallet",
                    EntityId: fw.Id,
                    UserName: tradie?.BusinessName,
                    Amount: txAfterFreeze.Sum(t => t.Amount),
                    DetectedAt: now));
            }
        }

        var sorted = alerts.OrderByDescending(a => a.Severity switch
        {
            "Critical" => 3,
            "High" => 2,
            "Medium" => 1,
            _ => 0
        }).ThenByDescending(a => a.DetectedAt).ToList();

        return Ok(sorted);
    }

    [HttpGet("transactions")]
    [ProducesResponseType(typeof(AdminPagedResult<AdminTransactionDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTransactions(
        [FromQuery] string? type = null,
        [FromQuery] decimal? minAmount = null,
        [FromQuery] decimal? maxAmount = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken cancellationToken = default)
    {
        var allTransactions = await _unitOfWork.Transactions.GetAllAsync(cancellationToken);
        var query = allTransactions.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(type) &&
            Enum.TryParse<TransactionType>(type, true, out var parsedType))
        {
            query = query.Where(t => t.Type == parsedType);
        }

        if (minAmount.HasValue)
            query = query.Where(t => t.Amount >= minAmount.Value);

        if (maxAmount.HasValue)
            query = query.Where(t => t.Amount <= maxAmount.Value);

        var transactions = query.OrderByDescending(t => t.CreatedAt).ToList();
        var totalCount = transactions.Count;
        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);
        var pagedItems = transactions.Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new AdminTransactionDto(
                Id: t.Id,
                ReferenceNumber: t.ReferenceNumber,
                Type: t.Type,
                Amount: t.Amount,
                Description: t.Description,
                WalletId: t.WalletId,
                EscrowAccountId: t.EscrowAccountId,
                BalanceAfter: t.BalanceAfter,
                CreatedAt: t.CreatedAt))
            .ToList();

        return Ok(new AdminPagedResult<AdminTransactionDto>(
            Items: pagedItems,
            TotalCount: totalCount,
            Page: page,
            PageSize: pageSize,
            TotalPages: totalPages,
            HasNextPage: page < totalPages,
            HasPreviousPage: page > 1));
    }
}
