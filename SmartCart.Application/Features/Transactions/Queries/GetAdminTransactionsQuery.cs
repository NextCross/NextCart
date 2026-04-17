using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Transactions.Queries;

public class GetAdminTransactionsQuery : IRequest<ResponseModel<PaginatedAdminTransactionsResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Status { get; set; }
    public string? CartCode { get; set; }
    public string? PhoneNumber { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}

public class PaginatedAdminTransactionsResponse
{
    public List<AdminTransactionDto> Transactions { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
}

public class AdminTransactionDto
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
    public int DaysOverdue { get; set; }
}
