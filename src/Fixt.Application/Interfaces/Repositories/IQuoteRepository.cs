using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IQuoteRepository : IRepository<Quote>
{
    Task<Quote?> GetWithMilestonesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Quote>> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Quote>> GetByTradieIdAsync(Guid tradieProfileId, CancellationToken cancellationToken = default);
    Task<bool> HasTradieQuotedAsync(Guid jobId, Guid tradieProfileId, CancellationToken cancellationToken = default);
}
