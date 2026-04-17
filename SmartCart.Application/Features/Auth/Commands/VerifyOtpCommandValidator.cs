using FluentValidation;

namespace SmartCart.Application.Features.Auth.Commands;

public class VerifyOtpCommandValidator : AbstractValidator<VerifyOtpCommand>
{
    public VerifyOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty().WithMessage("Phone number is required")
            .Matches(@"^\+?[1-9]\d{1,14}$").WithMessage("Phone number must be valid");

        RuleFor(x => x.OtpCode)
            .NotEmpty().WithMessage("OTP code is required")
            .Length(6).WithMessage("OTP code must be 6 digits");

        RuleFor(x => x.StoreCode)
            .NotEmpty().WithMessage("Store code is required")
            .MaximumLength(50).WithMessage("Store code must not exceed 50 characters");
    }
}
