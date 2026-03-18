namespace Fixt.Application.Interfaces.Repositories;

/// <summary>
/// Unit of Work pattern for coordinating changes across multiple repositories.
/// </summary>
public interface IUnitOfWork : IDisposable
{
    IUserRepository Users { get; }
    IClientProfileRepository ClientProfiles { get; }
    ITradieProfileRepository TradieProfiles { get; }
    ISubcontractorProfileRepository SubcontractorProfiles { get; }
    IJobRepository Jobs { get; }
    IQuoteRepository Quotes { get; }
    IMilestoneRepository Milestones { get; }
    IEscrowAccountRepository EscrowAccounts { get; }
    IWalletRepository Wallets { get; }
    ITransactionRepository Transactions { get; }
    IPayoutRepository Payouts { get; }
    IReviewRepository Reviews { get; }
    IDisputeRepository Disputes { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
