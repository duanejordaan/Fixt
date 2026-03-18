using Fixt.Application.Common;

namespace Fixt.Application.Interfaces.Services;

/// <summary>
/// Email service for transactional emails.
/// </summary>
public interface IEmailService
{
    Task<Result> SendEmailAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default);

    Task<Result> SendTemplatedEmailAsync(
        string to,
        string templateId,
        Dictionary<string, string> templateData,
        CancellationToken cancellationToken = default);
}
