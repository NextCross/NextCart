using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Auth.Commands;

public class RequestOtpCommand : IRequest<ResponseModel<RequestOtpResponse>>
{
    public string PhoneNumber { get; set; } = null!;
    public string StoreCode { get; set; } = null!;
}

public class RequestOtpResponse
{
    public bool Success { get; set; }
    public string? RequestId { get; set; }
    public int ExpiresInSeconds { get; set; } = 600;
    public string? Message { get; set; }
}
