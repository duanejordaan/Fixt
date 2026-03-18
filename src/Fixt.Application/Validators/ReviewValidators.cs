using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateReviewRequestValidator : AbstractValidator<CreateReviewRequest>
{
    public CreateReviewRequestValidator()
    {
        RuleFor(x => x.Rating)
            .InclusiveBetween(1, 5).WithMessage("Rating must be between 1 and 5.");

        RuleFor(x => x.QualityRating)
            .InclusiveBetween(1, 5).WithMessage("Quality rating must be between 1 and 5.")
            .When(x => x.QualityRating.HasValue);

        RuleFor(x => x.CommunicationRating)
            .InclusiveBetween(1, 5).WithMessage("Communication rating must be between 1 and 5.")
            .When(x => x.CommunicationRating.HasValue);

        RuleFor(x => x.TimelinessRating)
            .InclusiveBetween(1, 5).WithMessage("Timeliness rating must be between 1 and 5.")
            .When(x => x.TimelinessRating.HasValue);

        RuleFor(x => x.ValueRating)
            .InclusiveBetween(1, 5).WithMessage("Value rating must be between 1 and 5.")
            .When(x => x.ValueRating.HasValue);

        RuleFor(x => x.Comment)
            .MaximumLength(2000).WithMessage("Comment cannot exceed 2000 characters.")
            .When(x => !string.IsNullOrEmpty(x.Comment));
    }
}

public class TradieRespondRequestValidator : AbstractValidator<TradieRespondRequest>
{
    public TradieRespondRequestValidator()
    {
        RuleFor(x => x.Response)
            .NotEmpty().WithMessage("Response text is required.")
            .MaximumLength(2000).WithMessage("Response cannot exceed 2000 characters.");
    }
}
