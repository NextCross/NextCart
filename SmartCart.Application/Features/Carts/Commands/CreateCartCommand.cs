using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Commands;

public class CreateCartCommand : IRequest<ResponseModel<CreateCartResponse>>
{
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public string? QrPayloadVersion { get; set; }
}

public class CreateCartResponse
{
    public bool Success { get; set; }
    public string CartId { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public int Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public string? Message { get; set; }
}
