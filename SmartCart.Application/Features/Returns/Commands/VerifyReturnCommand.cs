using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Returns.Commands;

public class VerifyReturnCommand : IRequest<ResponseModel<VerifyReturnResponse>>
{
    public string ReturnQrPayload { get; set; } = null!;
    public string? DeviceId { get; set; }
}

public class VerifyReturnResponse
{
    public bool Success { get; set; }
    public CartDto? Cart { get; set; }
    public DateTime ReturnedAt { get; set; }
    public string? Message { get; set; }
}

public class CartDto
{
    public string Id { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
}
