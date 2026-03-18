using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface ISubcontractorProfileRepository : IRepository<SubcontractorProfile>
{
    Task<SubcontractorProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<SubcontractorProfile>> GetByTradieIdAsync(Guid tradieId, CancellationToken cancellationToken = default);
}
