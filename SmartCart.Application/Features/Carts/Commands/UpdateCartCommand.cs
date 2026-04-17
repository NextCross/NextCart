using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Commands;

public class UpdateCartCommand : IRequest<ResponseModel<UpdateCartResponse>>
{
    public string CartId { get; set; } = null!;
    public string? Label { get; set; }
    public string? Status { get; set; }
}

public class UpdateCartResponse
{
    public bool Success { get; set; }
    public string CartId { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public int Status { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public string? Message { get; set; }
}
