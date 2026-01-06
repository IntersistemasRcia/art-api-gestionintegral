using APIArt.core.Vms;
using ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetAll;
using ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByCuit;
using ArtApiGestionIntegral.logic.Features.Prestadores.Queries.GetByRazonSocial;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class PrestadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public PrestadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<PrestadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new PrestadoresGetAllQuery());

        return Ok(result);
    }

    [HttpGet("RazonSocial")]
    [ProducesResponseType(typeof(IReadOnlyList<PrestadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRazonSocialAsync([FromQuery] PrestadoresGetByRazonSocialQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("CUIT")]
    [ProducesResponseType(typeof(PrestadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRazonSocialAsync([FromQuery] PrestadoresGetByCuitQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
