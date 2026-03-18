using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IClientProfileRepository : IRepository<ClientProfile>
{
    Task<ClientProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ClientProfile?> GetWithJobsAsync(Guid id, CancellationToken cancellationToken = default);
}
