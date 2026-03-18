using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class CreateJobRequestValidator : AbstractValidator<CreateJobRequest>
{
    public CreateJobRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Job title is required.")
            .MaximumLength(200).WithMessage("Job title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Job description is required.")
            .MaximumLength(4000).WithMessage("Job description cannot exceed 4000 characters.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MaximumLength(100).WithMessage("Category cannot exceed 100 characters.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("Province is required.")
            .MaximumLength(50).WithMessage("Province cannot exceed 50 characters.");

        RuleFor(x => x.PostalCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.")
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.")
            .When(x => x.Longitude.HasValue);

        RuleFor(x => x.GooglePlaceId)
            .MaximumLength(300).WithMessage("Google Place ID is too long.")
            .When(x => !string.IsNullOrEmpty(x.GooglePlaceId));

        RuleFor(x => x.BudgetMin)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum budget cannot be negative.")
            .When(x => x.BudgetMin.HasValue);

        RuleFor(x => x.BudgetMax)
            .GreaterThanOrEqualTo(0).WithMessage("Maximum budget cannot be negative.")
            .GreaterThanOrEqualTo(x => x.BudgetMin ?? 0)
                .WithMessage("Maximum budget must be greater than or equal to minimum budget.")
            .When(x => x.BudgetMax.HasValue);

        RuleFor(x => x.PreferredStartDate)
            .GreaterThan(DateTime.UtcNow.AddDays(-1))
                .WithMessage("Preferred start date cannot be in the past.")
            .When(x => x.PreferredStartDate.HasValue);

        RuleFor(x => x.Urgency)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Urgency));
    }
}

public class UpdateJobRequestValidator : AbstractValidator<UpdateJobRequest>
{
    public UpdateJobRequestValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("Job title is required.")
            .MaximumLength(200).WithMessage("Job title cannot exceed 200 characters.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Job description is required.")
            .MaximumLength(4000).WithMessage("Job description cannot exceed 4000 characters.");

        RuleFor(x => x.Category)
            .NotEmpty().WithMessage("Category is required.")
            .MaximumLength(100).WithMessage("Category cannot exceed 100 characters.");

        RuleFor(x => x.Address)
            .NotEmpty().WithMessage("Address is required.")
            .MaximumLength(500).WithMessage("Address cannot exceed 500 characters.");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City is required.")
            .MaximumLength(100).WithMessage("City cannot exceed 100 characters.");

        RuleFor(x => x.Province)
            .NotEmpty().WithMessage("Province is required.")
            .MaximumLength(50).WithMessage("Province cannot exceed 50 characters.");

        RuleFor(x => x.PostalCode)
            .MaximumLength(10)
            .When(x => !string.IsNullOrEmpty(x.PostalCode));

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90).WithMessage("Latitude must be between -90 and 90.")
            .When(x => x.Latitude.HasValue);

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180).WithMessage("Longitude must be between -180 and 180.")
            .When(x => x.Longitude.HasValue);

        RuleFor(x => x.GooglePlaceId)
            .MaximumLength(300).WithMessage("Google Place ID is too long.")
            .When(x => !string.IsNullOrEmpty(x.GooglePlaceId));

        RuleFor(x => x.BudgetMin)
            .GreaterThanOrEqualTo(0).WithMessage("Minimum budget cannot be negative.")
            .When(x => x.BudgetMin.HasValue);

        RuleFor(x => x.BudgetMax)
            .GreaterThanOrEqualTo(0).WithMessage("Maximum budget cannot be negative.")
            .GreaterThanOrEqualTo(x => x.BudgetMin ?? 0)
                .WithMessage("Maximum budget must be greater than or equal to minimum budget.")
            .When(x => x.BudgetMax.HasValue);

        RuleFor(x => x.PreferredStartDate)
            .GreaterThan(DateTime.UtcNow.AddDays(-1))
                .WithMessage("Preferred start date cannot be in the past.")
            .When(x => x.PreferredStartDate.HasValue);

        RuleFor(x => x.Urgency)
            .MaximumLength(50)
            .When(x => !string.IsNullOrEmpty(x.Urgency));
    }
}
