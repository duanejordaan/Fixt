using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class TransactionRepository : Repository<Transaction>, ITransactionRepository
{
    public TransactionRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Transaction?> GetByReferenceAsync(
        string referenceNumber,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(t => t.ReferenceNumber == referenceNumber, cancellationToken);
    }

    public async Task<IReadOnlyList<Transaction>> GetByEscrowIdAsync(
        Guid escrowAccountId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.EscrowAccountId == escrowAccountId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Transaction>> GetByWalletIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(t => t.WalletId == walletId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Calculates wallet balance from transaction ledger.
    /// This should match the cached AvailableBalance on Wallet.
    /// </summary>
    public async Task<decimal> GetWalletBalanceAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        var transactions = await DbSet
            .Where(t => t.WalletId == walletId)
            .ToListAsync(cancellationToken);

        decimal balance = 0;
        foreach (var t in transactions)
        {
            switch (t.Type)
            {
                case TransactionType.EscrowRelease:
                    balance += t.Amount;
                    break;
                case TransactionType.SubcontractorPayout:
                case TransactionType.Withdrawal:
                case TransactionType.PlatformFee:
                    balance -= t.Amount;
                    break;
                case TransactionType.Adjustment:
                    // Adjustments can be positive or negative based on context
                    balance += t.Amount;
                    break;
                case TransactionType.Reversal:
                    // Reversals restore the original amount
                    balance += t.Amount;
                    break;
            }
        }

        return balance;
    }

    /// <summary>
    /// Calculates escrow held balance from transaction ledger.
    /// This should match the cached HeldAmount on EscrowAccount.
    /// </summary>
    public async Task<decimal> GetEscrowBalanceAsync(
        Guid escrowAccountId,
        CancellationToken cancellationToken = default)
    {
        var transactions = await DbSet
            .Where(t => t.EscrowAccountId == escrowAccountId)
            .ToListAsync(cancellationToken);

        decimal balance = 0;
        foreach (var t in transactions)
        {
            switch (t.Type)
            {
                case TransactionType.EscrowDeposit:
                    balance += t.Amount;
                    break;
                case TransactionType.EscrowRelease:
                case TransactionType.EscrowRefund:
                    balance -= t.Amount;
                    break;
            }
        }

        return balance;
    }
}
