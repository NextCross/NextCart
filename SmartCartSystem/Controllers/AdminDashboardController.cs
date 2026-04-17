using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCart.Application.Features.Dashboard.Queries;
using SmartCart.Application.ResponseModel;

namespace SmartCartSystem.Controllers;

[Authorize(Roles = "Admin")]
[ApiController]
[Route("api/v1/admin/[controller]")]
public class AdminDashboardController : BaseController
{
    public AdminDashboardController(IMediator mediator) : base(mediator)
    {
    }

    [HttpGet("summary")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetDashboardSummaryQuery(), cancellationToken);
        return StatusCode(result.StatusCode, result);
    }

    [HttpGet("activity")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> GetActivity(
        [FromQuery] int daysBack = 7,
        CancellationToken cancellationToken = default)
    {
        var result = await _mediator.Send(new GetDashboardActivityQuery { DaysBack = daysBack }, cancellationToken);
        return StatusCode(result.StatusCode, result);
    }
}
