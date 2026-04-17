using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Transactions.Commands;

public class ForceCloseTransactionCommand : IRequest<ResponseModel<ForceCloseTransactionResponse>>
{
    public string TransactionId { get; set; } = null!;
    public string? Notes { get; set; }
}

public class ForceCloseTransactionResponse
{
    public bool Success { get; set; }
    public string TransactionId { get; set; } = null!;
    public int Status { get; set; }
    public string StatusName { get; set; } = null!;
    public DateTime? ClosedAt { get; set; }
    public string? Message { get; set; }
}
