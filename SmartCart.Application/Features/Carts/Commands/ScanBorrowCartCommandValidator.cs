using FluentValidation;

namespace SmartCart.Application.Features.Carts.Commands;

public class ScanBorrowCartCommandValidator : AbstractValidator<ScanBorrowCartCommand>
{
    public ScanBorrowCartCommandValidator()
    {
        RuleFor(x => x.QrData)
            .NotEmpty().WithMessage("QR data is required")
            .MinimumLength(3).WithMessage("QR data must be at least 3 characters");
    }
}
