using Fixt.Application.Interfaces.Repositories;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Fixt.Persistence.Repositories;

public class PayoutRepository : Repository<Payout>, IPayoutRepository
{
    public PayoutRepository(FixtDbContext context) : base(context)
    {
    }

    public async Task<IReadOnlyList<Payout>> GetByWalletIdAsync(
        Guid walletId,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.WalletId == walletId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Payout>> GetByStatusAsync(
        WithdrawalStatus status,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Payout>> GetPendingApprovalAsync(
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Where(p => p.Status == WithdrawalStatus.AwaitingApproval)
            .OrderBy(p => p.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<Payout?> GetWithTransactionsAsync(
        Guid id,
        CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(p => p.Transactions)
            .Include(p => p.Wallet)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
    }
}
