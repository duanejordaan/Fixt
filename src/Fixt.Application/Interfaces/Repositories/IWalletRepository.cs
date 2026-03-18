using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IWalletRepository : IRepository<Wallet>
{
    Task<Wallet?> GetByTradieIdAsync(Guid tradieProfileId, CancellationToken cancellationToken = default);
    Task<Wallet?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Wallet?> GetWithPayoutsAsync(Guid id, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Gets wallet with row-level lock for financial operations.
    /// </summary>
    Task<Wallet?> GetForUpdateAsync(Guid id, CancellationToken cancellationToken = default);
}
