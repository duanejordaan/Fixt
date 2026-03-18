using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IEscrowAccountRepository : IRepository<EscrowAccount>
{
    Task<EscrowAccount?> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<EscrowAccount?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets escrow with row-level lock for financial operations.
    /// </summary>
    Task<EscrowAccount?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets escrow by job ID with row-level lock.
    /// </summary>
    Task<EscrowAccount?> GetByJobIdForUpdateAsync(Guid jobId, CancellationToken cancellationToken = default);
}
