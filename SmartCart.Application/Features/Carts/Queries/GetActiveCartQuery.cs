using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetActiveCartQuery : IRequest<ResponseModel<ActiveCartResponse?>>
{
}

public class ActiveCartResponse
{
    public string TransactionId { get; set; } = null!;
    public string CartId { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? CartLabel { get; set; }
    public int CartStatus { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ExpectedReturnAt { get; set; }
    public int TransactionStatus { get; set; }
}
