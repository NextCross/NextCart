using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCart.Application.Features.Carts.Queries;
using SmartCart.Application.Features.Users.Queries;
using SmartCart.Application.ResponseModel;

namespace SmartCartSystem.Controllers;

[Authorize]
[ApiController]
[Route("api/v1/[controller]")]
public class MeController : BaseController
{
    public MeController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetCurrentUser(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetCurrentUserQuery(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("active-cart")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetActiveCart(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetActiveCartQuery(), cancellationToken);

        if (result == null)
            return NoContent();

        return StatusCode(result.StatusCode, result);
    }
}
