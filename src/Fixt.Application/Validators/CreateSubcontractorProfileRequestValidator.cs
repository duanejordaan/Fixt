using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateSubcontractorProfileRequestValidator : AbstractValidator<CreateSubcontractorProfileRequest>
{
    public CreateSubcontractorProfileRequestValidator()
    {
        RuleFor(x => x.PrimarySkill)
            .NotEmpty().WithMessage("Primary skill is required.")
            .MaximumLength(100).WithMessage("Primary skill cannot exceed 100 characters.");

        RuleFor(x => x.AdditionalSkills)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.AdditionalSkills));

        RuleFor(x => x.IdNumber)
            .Length(13).WithMessage("SA ID number must be 13 digits.")
            .Matches(@"^\d+$").WithMessage("SA ID number must contain only digits.")
            .When(x => !string.IsNullOrEmpty(x.IdNumber));

        RuleFor(x => x.BankName)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.BankName));

        RuleFor(x => x.BankAccountNumber)
            .MaximumLength(20)
            .Matches(@"^\d+$").WithMessage("Bank account number must contain only digits.")
            .When(x => !string.IsNullOrEmpty(x.BankAccountNumber));

        RuleFor(x => x.BankBranchCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.BankBranchCode));

        RuleFor(x => x.BankAccountType)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.BankAccountType));

        RuleFor(x => x.EWalletNumber)
            .MaximumLength(15)
            .Matches(@"^\d+$").WithMessage("eWallet number must contain only digits.")
            .When(x => !string.IsNullOrEmpty(x.EWalletNumber));
    }
}

public class UpdateSubcontractorProfileRequestValidator : AbstractValidator<UpdateSubcontractorProfileRequest>
{
    public UpdateSubcontractorProfileRequestValidator()
    {
        RuleFor(x => x.PrimarySkill)
            .NotEmpty().WithMessage("Primary skill is required.")
            .MaximumLength(100).WithMessage("Primary skill cannot exceed 100 characters.");

        RuleFor(x => x.AdditionalSkills)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.AdditionalSkills));

        RuleFor(x => x.BankName)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.BankName));

        RuleFor(x => x.BankAccountNumber)
            .MaximumLength(20)
            .Matches(@"^\d+$").WithMessage("Bank account number must contain only digits.")
            .When(x => !string.IsNullOrEmpty(x.BankAccountNumber));

        RuleFor(x => x.BankBranchCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.BankBranchCode));

        RuleFor(x => x.BankAccountType)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.BankAccountType));

        RuleFor(x => x.EWalletNumber)
            .MaximumLength(15)
            .Matches(@"^\d+$").WithMessage("eWallet number must contain only digits.")
            .When(x => !string.IsNullOrEmpty(x.EWalletNumber));
    }
}
