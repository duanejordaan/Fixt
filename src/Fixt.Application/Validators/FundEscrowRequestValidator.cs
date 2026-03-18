using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class FundEscrowRequestValidator : AbstractValidator<FundEscrowRequest>
{
    public FundEscrowRequestValidator()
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
    }
}
