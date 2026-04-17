using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Auth.Commands;

public class VerifyOtpCommand : IRequest<ResponseModel<VerifyOtpResponse>>
{
    public string PhoneNumber { get; set; } = null!;
    public string OtpCode { get; set; } = null!;
    public string StoreCode { get; set; } = null!;
}

public class VerifyOtpResponse
{
    public bool Success { get; set; }
    public string? AccessToken { get; set; }
    public string? RefreshToken { get; set; }
    public UserDto? User { get; set; }
    public string? Message { get; set; }
}

public class UserDto
{
    public string Id { get; set; } = null!;
    public string PhoneNumber { get; set; } = null!;
    public bool IsVerified { get; set; }
}
