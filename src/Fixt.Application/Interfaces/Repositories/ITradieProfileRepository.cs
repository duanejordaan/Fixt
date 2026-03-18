using Fixt.Application.Common;
using Fixt.Domain.Entities;
using Fixt.Domain.Enums;

namespace Fixt.Application.Interfaces.Repositories;

public interface ITradieProfileRepository : IRepository<TradieProfile>
{
    Task<TradieProfile?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<TradieProfile?> GetWithWalletAsync(Guid id, CancellationToken cancellationToken = default);
    Task<TradieProfile?> GetWithQuotesAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<TradieProfile>> SearchAsync(
        string? trade,
        string? location,
        VerificationStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Find verified tradies matching job criteria for notifications.
    /// </summary>
    Task<IReadOnlyList<TradieProfile>> FindMatchingTradiesAsync(
        string jobCategory,
        string jobCity,
        CancellationToken cancellationToken = default);
}
