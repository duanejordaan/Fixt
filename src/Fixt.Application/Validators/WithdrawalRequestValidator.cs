using Fixt.Application.DTOs;
using Fixt.Domain.Enums;
using FluentValidation;

namespace Fixt.Application.Validators;

public class WithdrawalRequestValidator : AbstractValidator<WithdrawalRequest>
{
    private const decimal MinimumWithdrawalAmount = 100m; // R100 minimum

    public WithdrawalRequestValidator()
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
            .GreaterThanOrEqualTo(MinimumWithdrawalAmount)
            .WithMessage($"Minimum withdrawal amount is R{MinimumWithdrawalAmount}.");

        RuleFor(x => x.Method)
            .IsInEnum()
            .WithMessage("Invalid withdrawal method.");

        // Bank transfer validation
        When(x => x.Method == WithdrawalMethod.BankEft || x.Method == WithdrawalMethod.InstantEft, () =>
        {
            RuleFor(x => x.BankName)
                .NotEmpty()
                .WithMessage("Bank name is required for bank transfers.")
                .MaximumLength(100)
                .WithMessage("Bank name cannot exceed 100 characters.");

            RuleFor(x => x.BankAccountNumber)
                .NotEmpty()
                .WithMessage("Bank account number is required for bank transfers.")
                .Matches("^[0-9]+$")
                .WithMessage("Bank account number must contain only digits.")
                .MinimumLength(6)
                .WithMessage("Bank account number must be at least 6 digits.")
                .MaximumLength(20)
                .WithMessage("Bank account number cannot exceed 20 digits.");

            RuleFor(x => x.BankBranchCode)
                .NotEmpty()
                .WithMessage("Bank branch code is required for bank transfers.")
                .Matches("^[0-9]+$")
                .WithMessage("Bank branch code must contain only digits.")
                .Length(6)
                .WithMessage("Bank branch code must be exactly 6 digits.");

            RuleFor(x => x.BankAccountHolderName)
                .NotEmpty()
                .WithMessage("Account holder name is required for bank transfers.")
                .MaximumLength(100)
                .WithMessage("Account holder name cannot exceed 100 characters.");
        });

        // eWallet validation
        When(x => x.Method == WithdrawalMethod.EWallet, () =>
        {
            RuleFor(x => x.EWalletNumber)
                .NotEmpty()
                .WithMessage("eWallet number is required for eWallet withdrawals.")
                .Matches(@"^(\+27|0)[0-9]{9}$")
                .WithMessage("eWallet number must be a valid South African mobile number (e.g., 0821234567 or +27821234567).");
        });
    }
}
