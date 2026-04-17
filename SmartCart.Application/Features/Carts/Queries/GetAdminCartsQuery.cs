using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetAdminCartsQuery : IRequest<ResponseModel<PaginatedCartsResponse>>
{
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
    public string? Status { get; set; }
    public string? CartCode { get; set; }
    public string? Label { get; set; }
}

public class PaginatedCartsResponse
{
    public List<AdminCartDto> Carts { get; set; } = new();
    public int TotalCount { get; set; }
    public int PageNumber { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (TotalCount + PageSize - 1) / PageSize;
}

public class AdminCartDto
{
    public string Id { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public int Status { get; set; }
    public string StatusName { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public int ActiveTransactionCount { get; set; }
    public int TotalTransactionCount { get; set; }
}
