using Fixt.Application.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Fixt.Api.Controllers;

/// <summary>
/// Admin-only reconciliation endpoints that compare cached balances
/// against ledger-calculated balances. Validates the PRD rule:
/// "Cached balances allowed only with reconciliation."
/// </summary>
[Authorize(Policy = "RequireAdminRole")]
[Route("api/admin/reconciliation")]
public class AdminReconciliationController : ApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<AdminReconciliationController> _logger;

    public AdminReconciliationController(IUnitOfWork unitOfWork, ILogger<AdminReconciliationController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Compare cached wallet balances against ledger-calculated balances.
    /// Returns any mismatches with details.
    /// </summary>
    [HttpGet("wallets")]
    [ProducesResponseType(typeof(ReconciliationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReconcileWallets(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting wallet reconciliation...");

        var wallets = await _unitOfWork.Wallets.GetAllAsync(cancellationToken);
        var mismatches = new List<BalanceMismatch>();
        var checkedCount = 0;

        foreach (var wallet in wallets)
        {
            checkedCount++;
            var ledgerBalance = await _unitOfWork.Transactions.GetWalletBalanceAsync(wallet.Id, cancellationToken);

            if (wallet.AvailableBalance != ledgerBalance)
            {
                mismatches.Add(new BalanceMismatch(
                    EntityType: "Wallet",
                    EntityId: wallet.Id,
                    CachedBalance: wallet.AvailableBalance,
                    LedgerBalance: ledgerBalance,
                    Difference: wallet.AvailableBalance - ledgerBalance,
                    Details: $"Wallet for tradie profile {wallet.TradieProfileId}"));

                _logger.LogWarning(
                    "Wallet balance mismatch for {WalletId}: cached={Cached}, ledger={Ledger}, diff={Diff}",
                    wallet.Id, wallet.AvailableBalance, ledgerBalance,
                    wallet.AvailableBalance - ledgerBalance);
            }
        }

        var result = new ReconciliationResult(
            EntityType: "Wallet",
            TotalChecked: checkedCount,
            MismatchCount: mismatches.Count,
            IsHealthy: mismatches.Count == 0,
            Mismatches: mismatches,
            CheckedAt: DateTime.UtcNow);

        _logger.LogInformation(
            "Wallet reconciliation complete. Checked: {Checked}, Mismatches: {Mismatches}",
            checkedCount, mismatches.Count);

        return Ok(result);
    }

    /// <summary>
    /// Compare cached escrow balances against ledger-calculated balances.
    /// Returns any mismatches with details.
    /// </summary>
    [HttpGet("escrow")]
    [ProducesResponseType(typeof(ReconciliationResult), StatusCodes.Status200OK)]
    public async Task<IActionResult> ReconcileEscrow(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Starting escrow reconciliation...");

        var escrowAccounts = await _unitOfWork.EscrowAccounts.GetAllAsync(cancellationToken);
        var mismatches = new List<BalanceMismatch>();
        var checkedCount = 0;

        foreach (var escrow in escrowAccounts)
        {
            checkedCount++;
            var ledgerBalance = await _unitOfWork.Transactions.GetEscrowBalanceAsync(escrow.Id, cancellationToken);

            if (escrow.HeldAmount != ledgerBalance)
            {
                mismatches.Add(new BalanceMismatch(
                    EntityType: "EscrowAccount",
                    EntityId: escrow.Id,
                    CachedBalance: escrow.HeldAmount,
                    LedgerBalance: ledgerBalance,
                    Difference: escrow.HeldAmount - ledgerBalance,
                    Details: $"Escrow for job {escrow.JobId} (Total: {escrow.TotalAmount:C}, Funded: {escrow.FundedAmount:C}, Released: {escrow.ReleasedAmount:C}, Refunded: {escrow.RefundedAmount:C})"));

                _logger.LogWarning(
                    "Escrow balance mismatch for {EscrowId}: cached={Cached}, ledger={Ledger}, diff={Diff}",
                    escrow.Id, escrow.HeldAmount, ledgerBalance,
                    escrow.HeldAmount - ledgerBalance);
            }
        }

        var result = new ReconciliationResult(
            EntityType: "EscrowAccount",
            TotalChecked: checkedCount,
            MismatchCount: mismatches.Count,
            IsHealthy: mismatches.Count == 0,
            Mismatches: mismatches,
            CheckedAt: DateTime.UtcNow);

        _logger.LogInformation(
            "Escrow reconciliation complete. Checked: {Checked}, Mismatches: {Mismatches}",
            checkedCount, mismatches.Count);

        return Ok(result);
    }
}

#region Reconciliation DTOs

public record ReconciliationResult(
    string EntityType,
    int TotalChecked,
    int MismatchCount,
    bool IsHealthy,
    IReadOnlyList<BalanceMismatch> Mismatches,
    DateTime CheckedAt);

public record BalanceMismatch(
    string EntityType,
    Guid EntityId,
    decimal CachedBalance,
    decimal LedgerBalance,
    decimal Difference,
    string Details);

#endregion
