using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateClientProfileRequestValidator : AbstractValidator<CreateClientProfileRequest>
{
    public CreateClientProfileRequestValidator()
    {
        RuleFor(x => x.City)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.Province)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Province));

        RuleFor(x => x.PostalCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.CompanyName)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.CompanyName));

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.PreferredContactMethod)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.PreferredContactMethod));
    }
}

public class UpdateClientProfileRequestValidator : AbstractValidator<UpdateClientProfileRequest>
{
    public UpdateClientProfileRequestValidator()
    {
        RuleFor(x => x.City)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.City));

        RuleFor(x => x.Province)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Province));

        RuleFor(x => x.PostalCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.CompanyName)
            .MaximumLength(200)
            .When(x => !string.IsNullOrEmpty(x.CompanyName));

        RuleFor(x => x.Address)
            .MaximumLength(500)
            .When(x => !string.IsNullOrEmpty(x.Address));

        RuleFor(x => x.PreferredContactMethod)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.PreferredContactMethod));
    }
}
