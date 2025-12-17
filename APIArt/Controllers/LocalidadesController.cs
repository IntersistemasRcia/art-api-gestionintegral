using APIArt.core.Vms;
using APIArt.logic.Features.Localidades.Queries.GetByCodPostal;
using ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByCodigo;
using ArtApiGestionIntegral.logic.Features.Localidades.Queries.GetByNombre;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class LocalidadesController : BaseApiController
{
    private readonly IMediator _mediator;

    public LocalidadesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("CodPostal")]
    [ProducesResponseType(typeof(IReadOnlyList<LocalidadVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCodPostalAsync([FromQuery] LocalidadesGetByCodPostalQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);

    }
    [HttpGet("Codigo")]
    [ProducesResponseType(typeof(LocalidadVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCodigoAsync([FromQuery] LocalidadesGetByCodigoQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("Nombre")]
    [ProducesResponseType(typeof(IReadOnlyList<LocalidadVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByNombreAsync([FromQuery] LocalidadesGetByNombreQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
