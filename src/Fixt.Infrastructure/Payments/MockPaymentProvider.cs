using Fixt.Application.Common;
using Fixt.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Fixt.Infrastructure.Payments;

/// <summary>
/// Mock payment provider for development and testing.
/// Replace with actual PSP implementation when selected.
/// </summary>
public class MockPaymentProvider : IPaymentProvider
{
    private readonly ILogger<MockPaymentProvider> _logger;

    public MockPaymentProvider(ILogger<MockPaymentProvider> logger)
    {
        _logger = logger;
    }

    public Task<Result<PaymentInitiationResult>> InitiatePaymentAsync(
        PaymentInitiationRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Mock payment initiated: {IdempotencyKey}, Amount: {Amount} {Currency}",
            request.IdempotencyKey,
            request.Amount,
            request.Currency);

        var result = new PaymentInitiationResult(
            ExternalReference: $"MOCK-PAY-{Guid.NewGuid():N}",
            RedirectUrl: "https://mock-payment.example.com/pay",
            Status: "pending");

        return Task.FromResult(Result.Success(result));
    }

    public Task<Result<PaymentStatus>> GetPaymentStatusAsync(
        string externalReference,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Mock payment status check: {Reference}", externalReference);
        
        // Simulate completed payment for mock
        return Task.FromResult(Result.Success(PaymentStatus.Completed));
    }

    public Task<Result<PayoutResult>> ProcessPayoutAsync(
        PayoutRequest request,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation(
            "Mock payout processed: {IdempotencyKey}, Amount: {Amount} {Currency}, Method: {Method}",
            request.IdempotencyKey,
            request.Amount,
            request.Currency,
            request.Method);

        var result = new PayoutResult(
            ExternalReference: $"MOCK-PAYOUT-{Guid.NewGuid():N}",
            Status: "processing");

        return Task.FromResult(Result.Success(result));
    }

    public Task<Result<PayoutStatus>> GetPayoutStatusAsync(
        string externalReference,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Mock payout status check: {Reference}", externalReference);
        
        // Simulate completed payout for mock
        return Task.FromResult(Result.Success(PayoutStatus.Completed));
    }
}
