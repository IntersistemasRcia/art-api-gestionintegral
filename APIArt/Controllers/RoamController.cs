using APIArt.core.Vms;
using APIArt.logic.Features.ROAM.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class RoamController : BaseApiController
{
    private readonly IMediator _mediator;

    public RoamController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("Detalle")]
    [ProducesResponseType(typeof(IReadOnlyList<RoamVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByRazonSocialAsync([FromQuery] RoamGetByDetalleQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
