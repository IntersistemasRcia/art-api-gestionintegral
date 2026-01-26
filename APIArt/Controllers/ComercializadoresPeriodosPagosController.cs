using APIArt.Controllers;
using APIArt.core.Models;
using ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class ComercializadoresPeriodosPagosController : BaseApiController
{
    private readonly IMediator _mediator;

    public ComercializadoresPeriodosPagosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VComercializadorPeriodosPago>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] ComercializadoresPeriodosPagosGetAllQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
