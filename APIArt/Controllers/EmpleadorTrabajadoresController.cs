using APIArt.core.Vms;
using ArtApiGestionIntegral.logic.Features.EmpleadorTrabajadores.Queries.GetByCUIT;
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

    [HttpGet("CUIT")]
    [ProducesResponseType(typeof(IReadOnlyList<EmpleadorTrabajadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllByCUITAsync([FromQuery] EmpleadorTrabajadoresGetByCUITQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
