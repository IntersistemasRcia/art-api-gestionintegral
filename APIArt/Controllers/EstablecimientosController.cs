using APIArt.core.Vms;
using APIArt.logic.Features.Establecimientos.Commands.Patch;
using APIArt.logic.Features.Establecimientos.Queries.GetByEmpresa;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class EstablecimientosController : BaseApiController
{
    private readonly IMediator _mediator;

    public EstablecimientosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("Empresa/{cuit}")]
    [ProducesResponseType(typeof(IReadOnlyList<EstablecimientoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync(double cuit)
    {
        var result = await _mediator.Send(new EstablecimientosGetByEmpresaQuery(cuit));

        return Ok(result);
    }

    [HttpPut("{interno}")]
    [ProducesResponseType(typeof(EstablecimientoVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int interno, [FromBody] EstablecimientoUpdateVms dto)
    {
        var result = await _mediator.Send(
            new APIArt.logic.Features.Establecimientos.Commands.Update.EstablecimientosUpdateCommand(interno, dto)
        );

        return Ok(result);
    }

    [HttpPatch("{interno}")]
    [Consumes("application/json")]
    public async Task<IActionResult> PatchAsync(int interno, [FromBody] EstablecimientoPatchVms dto)
    {
        var result = await _mediator.Send(new EstablecimientosPatchCommand(interno, dto));
        return Ok(result);
    }

}
