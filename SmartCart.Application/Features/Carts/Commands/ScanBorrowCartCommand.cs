using MediatR;
using SmartCart.Application.ResponseModel;

namespace SmartCart.Application.Features.Carts.Commands;

public class ScanBorrowCartCommand : IRequest<ResponseModel<ScanBorrowCartResponse>>
{
    public string QrData { get; set; } = null!;
}

public class ScanBorrowCartResponse
{
    public bool Success { get; set; }
    public string? TransactionId { get; set; }
    public CartDto? Cart { get; set; }
    public DateTime BorrowedAt { get; set; }
    public string? Message { get; set; }
}

public class CartDto
{
    public string Id { get; set; } = null!;
    public string CartCode { get; set; } = null!;
    public string? Label { get; set; }
    public int Status { get; set; }
}
