using FluentValidation;

namespace SmartCart.Application.Features.Returns.Commands;

public class VerifyReturnCommandValidator : AbstractValidator<VerifyReturnCommand>
{
    public VerifyReturnCommandValidator()
    {
        RuleFor(x => x.ReturnQrPayload)
            .NotEmpty().WithMessage("Return QR payload is required");
    }
}
