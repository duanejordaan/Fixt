using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Repositories;

public interface IRefreshTokenRepository : IRepository<RefreshToken>
{
    Task<RefreshToken?> GetByTokenAsync(string hashedToken, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<RefreshToken>> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
    Task RevokeAllUserTokensAsync(Guid userId, string reason, string? ipAddress, CancellationToken cancellationToken = default);
    Task AddAndSaveAsync(RefreshToken token, CancellationToken cancellationToken = default);
}
