using Fixt.Application.DTOs;
using Fixt.Application.Interfaces.Services;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateQuoteRequestValidator : AbstractValidator<CreateQuoteRequest>
{
    public CreateQuoteRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Quote amount must be greater than zero.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Quote description is required.")
            .MaximumLength(4000).WithMessage("Quote description cannot exceed 4000 characters.");

        RuleFor(x => x.EstimatedDuration)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.EstimatedDuration));

        RuleFor(x => x.ProposedStartDate)
            .GreaterThan(DateTime.UtcNow.AddDays(-1))
                .WithMessage("Proposed start date cannot be in the past.")
            .When(x => x.ProposedStartDate.HasValue);

        RuleFor(x => x.ValidUntil)
            .GreaterThan(DateTime.UtcNow)
                .WithMessage("Valid until date must be in the future.")
            .When(x => x.ValidUntil.HasValue);

        RuleFor(x => x.TermsAndConditions)
            .MaximumLength(4000)
            .When(x => !string.IsNullOrEmpty(x.TermsAndConditions));

        RuleForEach(x => x.ProposedMilestones)
            .SetValidator(new CreateMilestoneRequestValidator())
            .When(x => x.ProposedMilestones != null && x.ProposedMilestones.Any());
    }
}

public class UpdateQuoteRequestValidator : AbstractValidator<UpdateQuoteRequest>
{
    public UpdateQuoteRequestValidator()
    {
        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Quote amount must be greater than zero.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Quote description is required.")
            .MaximumLength(4000).WithMessage("Quote description cannot exceed 4000 characters.");

        RuleFor(x => x.EstimatedDuration)
            .MaximumLength(100)
            .When(x => !string.IsNullOrEmpty(x.EstimatedDuration));

        RuleFor(x => x.ProposedStartDate)
            .GreaterThan(DateTime.UtcNow.AddDays(-1))
                .WithMessage("Proposed start date cannot be in the past.")
            .When(x => x.ProposedStartDate.HasValue);

        RuleFor(x => x.ValidUntil)
            .GreaterThan(DateTime.UtcNow)
                .WithMessage("Valid until date must be in the future.")
            .When(x => x.ValidUntil.HasValue);

        RuleFor(x => x.TermsAndConditions)
            .MaximumLength(4000)
            .When(x => !string.IsNullOrEmpty(x.TermsAndConditions));
    }
}

public class CreateMilestoneRequestValidator : AbstractValidator<CreateMilestoneRequest>
{
    public CreateMilestoneRequestValidator()
    {
        RuleFor(x => x.Order)
            .GreaterThanOrEqualTo(1).WithMessage("Milestone order must be at least 1.");

        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Milestone title is required.")
            .MaximumLength(200).WithMessage("Milestone title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Milestone description is required.")
            .MaximumLength(1000).WithMessage("Milestone description cannot exceed 1000 characters.");

        RuleFor(x => x.Amount)
            .GreaterThan(0).WithMessage("Milestone amount must be greater than zero.");

        RuleFor(x => x.DueDate)
            .GreaterThan(DateTime.UtcNow)
                .WithMessage("Due date must be in the future.")
            .When(x => x.DueDate.HasValue);
    }
}
