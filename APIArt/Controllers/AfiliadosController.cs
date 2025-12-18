using APIArt.core.Vms;
using APIArt.logic.Features.Afiliados.Queries.GetByCUIL;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class AfiliadosController : BaseApiController
{
    private readonly IMediator _mediator;

    public AfiliadosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("CUIL")]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCUILAsync([FromQuery] AfiliadosGetByCUILQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("CUIL2")]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCUIL2Async([FromQuery] AfiliadosGetByCUILQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
