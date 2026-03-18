using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class RefundEscrowRequestValidator : AbstractValidator<RefundEscrowRequest>
{
    public RefundEscrowRequestValidator()
    {
        RuleFor(x => x.IdempotencyKey)
            .NotEmpty()
            .WithMessage("Idempotency key is required.")
            .MinimumLength(8)
            .WithMessage("Idempotency key must be at least 8 characters.")
            .MaximumLength(64)
            .WithMessage("Idempotency key cannot exceed 64 characters.")
            .Matches("^[a-zA-Z0-9-_]+$")
            .WithMessage("Idempotency key can only contain alphanumeric characters, hyphens, and underscores.");

        RuleFor(x => x.Amount)
            .GreaterThan(0)
            .When(x => x.Amount.HasValue)
            .WithMessage("Refund amount must be greater than zero.");

        RuleFor(x => x.Reason)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Reason))
            .WithMessage("Reason cannot exceed 500 characters.");
    }
}
