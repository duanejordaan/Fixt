using Fixt.Application.Interfaces.Repositories;
using Fixt.Persistence.Repositories;
using Microsoft.EntityFrameworkCore.Storage;

namespace Fixt.Persistence;

/// <summary>
/// Unit of Work implementation coordinating changes across multiple repositories.
/// Uses lazy initialization for repository properties to share the same DbContext.
/// </summary>
public class UnitOfWork : IUnitOfWork
{
    private readonly FixtDbContext _context;
    private IDbContextTransaction? _transaction;
    private bool _disposed;

    // Lazy-initialized repository backing fields
    private IUserRepository? _users;
    private IClientProfileRepository? _clientProfiles;
    private ITradieProfileRepository? _tradieProfiles;
    private ISubcontractorProfileRepository? _subcontractorProfiles;
    private IJobRepository? _jobs;
    private IQuoteRepository? _quotes;
    private IMilestoneRepository? _milestones;
    private IEscrowAccountRepository? _escrowAccounts;
    private IWalletRepository? _wallets;
    private ITransactionRepository? _transactions;
    private IPayoutRepository? _payouts;
    private IReviewRepository? _reviews;
    private IDisputeRepository? _disputes;

    public UnitOfWork(FixtDbContext context)
    {
        _context = context;
    }

    public IUserRepository Users =>
        _users ??= new UserRepository(_context);

    public IClientProfileRepository ClientProfiles =>
        _clientProfiles ??= new ClientProfileRepository(_context);

    public ITradieProfileRepository TradieProfiles =>
        _tradieProfiles ??= new TradieProfileRepository(_context);

    public ISubcontractorProfileRepository SubcontractorProfiles =>
        _subcontractorProfiles ??= new SubcontractorProfileRepository(_context);

    public IJobRepository Jobs =>
        _jobs ??= new JobRepository(_context);

    public IQuoteRepository Quotes =>
        _quotes ??= new QuoteRepository(_context);

    public IMilestoneRepository Milestones =>
        _milestones ??= new MilestoneRepository(_context);

    public IEscrowAccountRepository EscrowAccounts =>
        _escrowAccounts ??= new EscrowAccountRepository(_context);

    public IWalletRepository Wallets =>
        _wallets ??= new WalletRepository(_context);

    public ITransactionRepository Transactions =>
        _transactions ??= new TransactionRepository(_context);

    public IPayoutRepository Payouts =>
        _payouts ??= new PayoutRepository(_context);

    public IReviewRepository Reviews =>
        _reviews ??= new ReviewRepository(_context);

    public IDisputeRepository Disputes =>
        _disputes ??= new DisputeRepository(_context);

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            await _context.SaveChangesAsync(cancellationToken);
            if (_transaction != null)
            {
                await _transaction.CommitAsync(cancellationToken);
            }
        }
        catch
        {
            await RollbackTransactionAsync(cancellationToken);
            throw;
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_transaction != null)
        {
            await _transaction.RollbackAsync(cancellationToken);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposed)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context.Dispose();
            }

            _disposed = true;
        }
    }
}
