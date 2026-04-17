using FluentValidation;

namespace SmartCart.Application.Features.Carts.Commands;

public class UpdateCartCommandValidator : AbstractValidator<UpdateCartCommand>
{
    public UpdateCartCommandValidator()
    {
        RuleFor(x => x.CartId)
            .NotEmpty().WithMessage("Cart ID is required");

        RuleFor(x => x.Label)
            .MaximumLength(100).WithMessage("Label must not exceed 100 characters")
            .When(x => !string.IsNullOrEmpty(x.Label));

        RuleFor(x => x.Status)
            .Must(BeValidCartStatus).WithMessage("Invalid cart status")
            .When(x => !string.IsNullOrEmpty(x.Status));
    }

    private static bool BeValidCartStatus(string? status)
    {
        if (string.IsNullOrEmpty(status))
            return true;

        return status.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Borrowed", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Inactive", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Maintenance", StringComparison.OrdinalIgnoreCase) ||
               status.Equals("Lost", StringComparison.OrdinalIgnoreCase);
    }
}
