using APIArt.Controllers;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTComercializadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
