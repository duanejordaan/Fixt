namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// DateTime service for testability.
/// </summary>
public interface IDateTimeService
{
    DateTime Now { get; }
    DateTime UtcNow { get; }
}
