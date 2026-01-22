using APIArt.Controllers;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTPolizasController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTPolizasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTPolizaVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTPolizasGetAllQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
