using FluentValidation;

namespace SmartCart.Application.Features.Transactions.Commands;

public class ForceCloseTransactionCommandValidator : AbstractValidator<ForceCloseTransactionCommand>
{
    public ForceCloseTransactionCommandValidator()
    {
        RuleFor(x => x.TransactionId)
            .NotEmpty().WithMessage("Transaction ID is required");

        RuleFor(x => x.Notes)
            .MaximumLength(500).WithMessage("Notes must not exceed 500 characters")
            .When(x => !string.IsNullOrEmpty(x.Notes));
    }
}
