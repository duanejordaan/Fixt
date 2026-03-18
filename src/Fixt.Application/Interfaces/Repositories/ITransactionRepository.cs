using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Repositories;

public interface ITransactionRepository : IRepository<Transaction>
{
    Task<Transaction?> GetByReferenceAsync(string referenceNumber, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByEscrowIdAsync(Guid escrowAccountId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Transaction>> GetByWalletIdAsync(Guid walletId, CancellationToken cancellationToken = default);
    Task<decimal> GetWalletBalanceAsync(Guid walletId, CancellationToken cancellationToken = default);
    Task<decimal> GetEscrowBalanceAsync(Guid escrowAccountId, CancellationToken cancellationToken = default);
}
