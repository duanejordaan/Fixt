using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class SubmitMilestoneRequestValidator : AbstractValidator<SubmitMilestoneRequest>
{
    public SubmitMilestoneRequestValidator()
    {
        RuleFor(x => x.CompletionNotes)
            .NotEmpty().WithMessage("Completion notes are required when submitting a milestone.")
            .MaximumLength(2000).WithMessage("Completion notes cannot exceed 2000 characters.");

        RuleFor(x => x.EvidenceUrls)
            .Must(urls => urls == null || urls.Count <= 20)
            .WithMessage("A maximum of 20 evidence files can be submitted.");

        RuleForEach(x => x.EvidenceUrls)
            .NotEmpty().WithMessage("Evidence URL cannot be empty.")
            .MaximumLength(500).WithMessage("Evidence URL cannot exceed 500 characters.")
            .When(x => x.EvidenceUrls != null && x.EvidenceUrls.Any());
    }
}

public class ApproveMilestoneRequestValidator : AbstractValidator<ApproveMilestoneRequest>
{
    public ApproveMilestoneRequestValidator()
    {
        RuleFor(x => x.IdempotencyKey)
            .NotEmpty().WithMessage("Idempotency key is required for financial operations.")
            .MaximumLength(200).WithMessage("Idempotency key cannot exceed 200 characters.");
    }
}

public class RejectMilestoneRequestValidator : AbstractValidator<RejectMilestoneRequest>
{
    public RejectMilestoneRequestValidator()
    {
        RuleFor(x => x.Reason)
            .NotEmpty().WithMessage("A reason is required when rejecting a milestone.")
            .MaximumLength(500).WithMessage("Rejection reason cannot exceed 500 characters.");
    }
}
