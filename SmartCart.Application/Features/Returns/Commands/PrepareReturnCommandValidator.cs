using FluentValidation;

namespace SmartCart.Application.Features.Returns.Commands;

public class PrepareReturnCommandValidator : AbstractValidator<PrepareReturnCommand>
{
    public PrepareReturnCommandValidator()
    {
    }
}
