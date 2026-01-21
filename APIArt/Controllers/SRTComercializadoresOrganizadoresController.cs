using APIArt.Controllers;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresOrganizadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresOrganizadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorOrganizadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTComercializadoresOrganizadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
