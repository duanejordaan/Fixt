using Fixt.Application.DTOs;
using FluentValidation;

namespace Fixt.Application.Validators;

public class SendMessageRequestValidator : AbstractValidator<SendMessageRequest>
{
    public SendMessageRequestValidator()
    {
        RuleFor(x => x.Content)
            .NotEmpty().WithMessage("Message content is required.")
            .MaximumLength(4000).WithMessage("Message cannot exceed 4000 characters.");
    }
}

public class StartConversationRequestValidator : AbstractValidator<StartConversationRequest>
{
    public StartConversationRequestValidator()
    {
        RuleFor(x => x.InitialMessage)
            .NotEmpty().WithMessage("Initial message is required.")
            .MaximumLength(4000).WithMessage("Message cannot exceed 4000 characters.");
    }
}
