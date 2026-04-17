using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Returns.Commands;

public class ManualReturnCommand : IRequest<ResponseModel<ManualReturnResponse>>
{
    public string TransactionId { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ManualReturnResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public int TransactionStatus { get; set; }
    public string StatusName { get; set; } = null!;
    public DateTime? ReturnedAt { get; set; }
    public string? Message { get; set; }
}
