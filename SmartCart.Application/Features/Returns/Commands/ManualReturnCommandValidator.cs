using FluentValidation;

namespace SmartCart.Application.Features.Returns.Commands;

public class ManualReturnCommandValidator : AbstractValidator<ManualReturnCommand>
{
    public ManualReturnCommandValidator()
    {
        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("Transaction ID is required");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
