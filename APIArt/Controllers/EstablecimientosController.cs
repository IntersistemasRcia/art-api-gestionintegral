using APIArt.core.Vms;
using APIArt.logic.Features.Establecimientos.Commands.Patch;
using APIArt.logic.Features.Establecimientos.Queries.GetByEmpresa;
using APIArt.logic.Features.Establecimientos.Queries.GetById;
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

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(EstablecimientoVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id, [FromQuery] EstablecimientosGetByIdParam param)
    {
        var result = await _mediator.Send(new EstablecimientosGetByIdQueryBuilder(param).WithId(id).Build());

        return Ok(result);
    }

    [HttpGet("Empresa/{cuit}")]
    [ProducesResponseType(typeof(IReadOnlyList<EstablecimientoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync(double cuit, [FromQuery] EstablecimientosGetByEmpresaParam param)
    {
        var result = await _mediator.Send(new EstablecimientosGetByEmpresaQueryBuilder(param).WithCUIT(cuit).Build());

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
