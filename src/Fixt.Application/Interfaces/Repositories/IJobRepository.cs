using Fixt.Application.Common;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Repositories;

public interface IJobRepository : IRepository<Job>
{
    Task<Job?> GetWithQuotesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Job?> GetWithMilestonesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Job?> GetWithEscrowAsync(Guid id, CancellationToken cancellationToken = default);
    Task<Job?> GetFullDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Job>> GetByClientIdAsync(Guid clientProfileId, CancellationToken cancellationToken = default);
    Task<PagedResult<Job>> SearchAsync(
        string? category,
        string? location,
        JobStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
