using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCart.Application.Features.Carts.Commands;
using SmartCart.Application.Features.Carts.Queries;
using SmartCart.Application.ResponseModel;

namespace SmartCartSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class CartsController : BaseController
{
    public CartsController(IMediator mediator) : base(mediator)
    {
    }

    [HttpPost("scan-borrow")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> ScanBorrow(ScanBorrowCartCommand command, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(command, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCart(string id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCartByIdQuery { CartId = id }, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
