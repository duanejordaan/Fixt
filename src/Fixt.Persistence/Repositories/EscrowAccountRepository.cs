using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class EscrowAccountRepository : Repository<EscrowAccount>, IEscrowAccountRepository
{
    public EscrowAccountRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<EscrowAccount?> GetByJobIdAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(e => e.Job)
            .FirstOrDefaultAsync(e => e.JobId == jobId, cancellationToken);
    }

    public async Task<EscrowAccount?> GetWithTransactionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(e => e.Job)
            .Include(e => e.Transactions.OrderByDescending(t => t.CreatedAt))
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }

    /// <summary>
    /// Gets escrow with row-level lock for financial operations.
    /// Uses UPDLOCK hint for SQL Server to prevent concurrent modifications.
    /// </summary>
    public async Task<EscrowAccount?> GetForUpdateAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FromSqlRaw("SELECT * FROM EscrowAccounts WITH (UPDLOCK, ROWLOCK) WHERE Id = {0}", id)
            .FirstOrDefaultAsync(cancellationToken);
    }

    /// <summary>
    /// Gets escrow by job ID with row-level lock.
    /// </summary>
    public async Task<EscrowAccount?> GetByJobIdForUpdateAsync(
        Guid jobId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FromSqlRaw("SELECT * FROM EscrowAccounts WITH (UPDLOCK, ROWLOCK) WHERE JobId = {0}", jobId)
            .FirstOrDefaultAsync(cancellationToken);
    }
}
