using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateTradieProfileRequestValidator : AbstractValidator<CreateTradieProfileRequest>
{
    public CreateTradieProfileRequestValidator()
    {
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("Business name is required.")
            .MaximumLength(200).WithMessage("Business name cannot exceed 200 characters.");

        RuleFor(x => x.PrimaryTrade)
            .NotEmpty().WithMessage("Primary trade is required.")
            .MaximumLength(100).WithMessage("Primary trade cannot exceed 100 characters.");

        RuleFor(x => x.RegistrationNumber)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.RegistrationNumber));

        RuleFor(x => x.AdditionalTrades)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.AdditionalTrades));

        RuleFor(x => x.YearsExperience)
            .GreaterThanOrEqualTo(0).WithMessage("Years of experience cannot be negative.")
            .LessThanOrEqualTo(70).WithMessage("Years of experience seems unrealistic.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ServiceAreas)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.ServiceAreas));
    }
}

public class UpdateTradieProfileRequestValidator : AbstractValidator<UpdateTradieProfileRequest>
{
    public UpdateTradieProfileRequestValidator()
    {
        RuleFor(x => x.BusinessName)
            .NotEmpty().WithMessage("Business name is required.")
            .MaximumLength(200).WithMessage("Business name cannot exceed 200 characters.");

        RuleFor(x => x.PrimaryTrade)
            .NotEmpty().WithMessage("Primary trade is required.")
            .MaximumLength(100).WithMessage("Primary trade cannot exceed 100 characters.");

        RuleFor(x => x.RegistrationNumber)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.RegistrationNumber));

        RuleFor(x => x.AdditionalTrades)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.AdditionalTrades));

        RuleFor(x => x.YearsExperience)
            .GreaterThanOrEqualTo(0).WithMessage("Years of experience cannot be negative.")
            .LessThanOrEqualTo(70).WithMessage("Years of experience seems unrealistic.");

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrEmpty(x.Description));

        RuleFor(x => x.ServiceAreas)
            .MaximumLength(1000)
            .When(x => !string.IsNullOrEmpty(x.ServiceAreas));
    }
}
