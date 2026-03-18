using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class WalletRepository : Repository<Wallet>, IWalletRepository
{
    public WalletRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<Wallet?> GetByTradieIdAsync(
        Guid tradieProfileId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(w => w.TradieProfileId == tradieProfileId, cancellationToken);
    }

    public async Task<Wallet?> GetWithTransactionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(w => w.Transactions.OrderByDescending(t => t.CreatedAt))
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    public async Task<Wallet?> GetWithPayoutsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(w => w.Payouts.OrderByDescending(p => p.CreatedAt))
            .FirstOrDefaultAsync(w => w.Id == id, cancellationToken);
    }

    /// <summary>
    /// Gets wallet with row-level lock for financial operations.
    /// Uses UPDLOCK hint for SQL Server to prevent concurrent modifications.
    /// </summary>
    public async Task<Wallet?> GetForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        // Use raw SQL with UPDLOCK hint for row-level locking
        return await DbSet
            .FromSqlRaw("SELECT * FROM Wallets WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}", id)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
