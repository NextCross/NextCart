using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Queries;

public class GetCartByIdQuery : IRequest<ResponseModel<CartDetailResponse>>
{
    public string CartId { get; set; } = null!;
}

public class CartDetailResponse
{
    public string Id { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public List<CartTransactionDetailDto> Transactions { get; set; } = new();
}

public class CartTransactionDetailDto
{
    public string Id { get; set; } = null!;
    public string UserPhoneNumber { get; set; } = null!;
    public int Status { get; set; }
    public DateTime BorrowedAt { get; set; }
    public DateTime? ReturnedAt { get; set; }
    public string BorrowMethod { get; set; } = null!;
    public string? ReturnMethod { get; set; }
}
