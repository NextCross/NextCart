using FluentValidation;

namespace SmartCart.Application.Features.Carts.Commands;

public class CreateCartCommandValidator : AbstractValidator<CreateCartCommand>
{
    public CreateCartCommandValidator()
    {
        RuleFor(x => x.CartCode)
            .NotEmpty().WithMessage("Cart code is required")
            .MinimumLength(3).WithMessage("Cart code must be at least 3 characters")
            .MaximumLength(50).WithMessage("Cart code must not exceed 50 characters");

        RuleFor(x => x.Label)
            .MaximumLength(100).WithMessage("Label must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Label));
    }
}
