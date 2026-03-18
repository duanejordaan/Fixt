using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Repositories;

public interface IPayoutRepository : IRepository<Payout>
{
    Task<IReadOnlyList<Payout>> GetByWalletIdAsync(Guid walletId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payout>> GetByStatusAsync(WithdrawalStatus status, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Payout>> GetPendingApprovalAsync(CancellationToken cancellationToken = default);
    Task<Payout?> GetWithTransactionsAsync(Guid id, CancellationToken cancellationToken = default);
}
