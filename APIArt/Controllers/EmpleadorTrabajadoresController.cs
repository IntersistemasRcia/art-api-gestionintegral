using APIArt.core.Vms;
using APIArt.logic.Features.EmpleadorTrabajadores.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class EmpleadorTrabajadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public EmpleadorTrabajadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("CUIL")]
    [ProducesResponseType(typeof(IReadOnlyList<EmpleadorTrabajadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllByCUILAsync([FromQuery] EmpleadorTrabajadoresGetByCUILQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
