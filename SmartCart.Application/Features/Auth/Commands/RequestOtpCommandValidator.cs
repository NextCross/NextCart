using FluentValidation;

namespace SmartCart.Application.Features.Auth.Commands;

public class RequestOtpCommandValidator : AbstractValidator<RequestOtpCommand>
{
    public RequestOtpCommandValidator()
    {
        RuleFor(x => x.PhoneNumber)
            .NotEmpty()
            .Matches(@"^\+?[1-9]\d{1,14}$")
            .WithMessage("Phone number must be valid");

        RuleFor(x => x.StoreCode)
            .NotEmpty()
            .MaximumLength(50);
    }
}
