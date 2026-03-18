using Fixt.Application.Common;
using Fixt.Domain.Entities;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Service for managing domain User entities alongside Identity users.
/// </summary>
public interface IDomainUserService
{
    Task<Result<User>> CreateDomainUserAsync(Guid userId, string email, string firstName, string lastName, string? phoneNumber, CancellationToken cancellationToken = default);
    Task<Result> UpdateLastLoginAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<Result> ConfirmEmailAsync(Guid userId, CancellationToken cancellationToken = default);
}
