using core.Vms;
using core.Features.Afiliados.Queries.GetByCUIL;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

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
}
