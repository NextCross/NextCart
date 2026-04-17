using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Transactions.Queries;

public class GetTransactionByIdQuery : IRequest<ResponseModel<TransactionDetailResponse>>
{
    public string TransactionId { get; set; } = null!;
}

public class TransactionDetailResponse
{
    public string Id { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string UserPhoneNumber { get; set; } = null!;
    public int Status { get; set; }
    public string StatusName { get; set; } = null!;
    public DateTime BorrowedAt { get; set; }
    public DateTime? ExpectedReturnAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string BorrowMethod { get; set; } = null!;
    public string? ReturnMethod { get; set; }
    public string? Notes { get; set; }
    public int DaysOverdue { get; set; }
}
