using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IReviewRepository : IRepository<Review>
{
    Task<Review?> GetByJobIdAsync(Guid jobId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Review>> GetByTradieIdAsync(Guid tradieProfileId, CancellationToken cancellationToken = default);
    Task<(decimal Average, int Count)> GetTradieRatingAsync(Guid tradieProfileId, CancellationToken cancellationToken = default);
}
