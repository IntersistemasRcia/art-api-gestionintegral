using APIArt.Controllers;
using APIArt.core.Models;
using ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class EmpleadorPagosComercializadorController : BaseApiController
{
    private readonly IMediator _mediator;

    public EmpleadorPagosComercializadorController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VEmpleadorPagosComercializador>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] EmpleadorPagosComercializadorGetAllQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
