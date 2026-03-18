using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Fixt.Api.Filters;

/// <summary>
/// Action filter that verifies HMAC-SHA256 webhook signatures.
/// The payment provider signs the request body with a shared secret.
/// The signature is expected in the X-Webhook-Signature header.
/// </summary>
[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
public class VerifyWebhookSignatureAttribute : Attribute, IAsyncActionFilter
{
    /// <summary>
    /// The header containing the HMAC-SHA256 signature (hex-encoded).
    /// </summary>
    public const string SignatureHeader = "X-Webhook-Signature";

    /// <summary>
    /// The header containing the webhook timestamp for replay protection.
    /// </summary>
    public const string TimestampHeader = "X-Webhook-Timestamp";

    /// <summary>
    /// Maximum allowed age for a webhook signature (5 minutes).
    /// Prevents replay attacks.
    /// </summary>
    private static readonly TimeSpan MaxSignatureAge = TimeSpan.FromMinutes(5);

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var configuration = context.HttpContext.RequestServices.GetRequiredService<IConfiguration>();
        var logger = context.HttpContext.RequestServices
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger<VerifyWebhookSignatureAttribute>();

        var webhookSecret = configuration["Webhook:Secret"];

        // If no webhook secret is configured, skip verification (development only)
        if (string.IsNullOrEmpty(webhookSecret))
        {
            var env = context.HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();
            if (env.IsDevelopment())
            {
                logger.LogWarning("Webhook signature verification skipped - no secret configured. Configure Webhook:Secret for production.");
                await next();
                return;
            }

            logger.LogError("Webhook secret not configured. Rejecting webhook request.");
            context.Result = new UnauthorizedObjectResult(new { message = "Webhook verification failed." });
            return;
        }

        // Get the signature from the header
        if (!context.HttpContext.Request.Headers.TryGetValue(SignatureHeader, out var signatureHeader)
            || string.IsNullOrEmpty(signatureHeader))
        {
            logger.LogWarning("Webhook request missing {Header} header.", SignatureHeader);
            context.Result = new UnauthorizedObjectResult(new { message = "Missing webhook signature." });
            return;
        }

        // Get the timestamp header for replay protection
        if (context.HttpContext.Request.Headers.TryGetValue(TimestampHeader, out var timestampHeader)
            && !string.IsNullOrEmpty(timestampHeader))
        {
            if (long.TryParse(timestampHeader, out var unixTimestamp))
            {
                var signatureTime = DateTimeOffset.FromUnixTimeSeconds(unixTimestamp);
                var age = DateTimeOffset.UtcNow - signatureTime;

                if (age > MaxSignatureAge || age < -MaxSignatureAge)
                {
                    logger.LogWarning(
                        "Webhook signature too old or in the future. Age: {Age}, Max: {MaxAge}",
                        age, MaxSignatureAge);
                    context.Result = new UnauthorizedObjectResult(new { message = "Webhook signature expired." });
                    return;
                }
            }
        }

        // Read the request body
        context.HttpContext.Request.EnableBuffering();
        context.HttpContext.Request.Body.Position = 0;
        using var reader = new StreamReader(context.HttpContext.Request.Body, Encoding.UTF8, leaveOpen: true);
        var requestBody = await reader.ReadToEndAsync();
        context.HttpContext.Request.Body.Position = 0;

        // Compute HMAC-SHA256 signature
        // The signed payload is: timestamp.body (if timestamp present) or just body
        var payload = !string.IsNullOrEmpty(timestampHeader)
            ? $"{timestampHeader}.{requestBody}"
            : requestBody;

        var expectedSignature = ComputeHmacSha256(payload, webhookSecret);
        var receivedSignature = signatureHeader.ToString();

        // Constant-time comparison to prevent timing attacks
        if (!CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(expectedSignature),
            Encoding.UTF8.GetBytes(receivedSignature)))
        {
            logger.LogWarning("Webhook signature verification failed.");
            context.Result = new UnauthorizedObjectResult(new { message = "Invalid webhook signature." });
            return;
        }

        logger.LogInformation("Webhook signature verified successfully.");
        await next();
    }

    private static string ComputeHmacSha256(string payload, string secret)
    {
        var keyBytes = Encoding.UTF8.GetBytes(secret);
        var payloadBytes = Encoding.UTF8.GetBytes(payload);

        using var hmac = new HMACSHA256(keyBytes);
        var hash = hmac.ComputeHash(payloadBytes);
        return BitConverter.ToString(hash).Replace("-", "").ToLowerInvariant();
    }
}
