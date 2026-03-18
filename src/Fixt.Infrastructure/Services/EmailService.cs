using Fixt.Application.Common;
using Fixt.Application.Interfaces.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Fixt.Infrastructure.Services;

/// <summary>
/// Email service implementation.
/// TODO: Implement actual email provider (SendGrid, Azure Communication Services, etc.)
/// </summary>
public class EmailService : IEmailService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailService> _logger;

    public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<Result> SendEmailAsync(
        string to,
        string subject,
        string htmlBody,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement actual email sending
        _logger.LogInformation("Email would be sent to {To} with subject: {Subject}", to, subject);
        await Task.CompletedTask;
        return Result.Success();
    }

    public async Task<Result> SendTemplatedEmailAsync(
        string to,
        string templateId,
        Dictionary<string, string> templateData,
        CancellationToken cancellationToken = default)
    {
        // TODO: Implement templated email sending
        _logger.LogInformation("Templated email would be sent to {To} using template: {TemplateId}", to, templateId);
        await Task.CompletedTask;
        return Result.Success();
    }
}
