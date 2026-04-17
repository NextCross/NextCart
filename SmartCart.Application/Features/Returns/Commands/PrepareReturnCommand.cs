using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Returns.Commands;

public class PrepareReturnCommand : IRequest<ResponseModel<PrepareReturnResponse>>
{
}

public class PrepareReturnResponse
{
    public bool Success { get; set; }
    public string? ReturnToken { get; set; }
    public string? ReturnQrPayload { get; set; }
    public DateTime ExpiresAt { get; set; }
    public int ExpiresInSeconds { get; set; } = 60;
    public string? Message { get; set; }
}
