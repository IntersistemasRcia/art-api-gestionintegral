using api.Controllers;
using ArtApiGestionIntegral.core.Vms;
using core.Features.SRTPolizas.Commands.Modalidad;
using core.Features.SRTPolizas.Queries.GetAll;
using core.Features.SRTPolizas.Queries.GetAllAcotado;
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
    public async Task<IActionResult> GetAllAsync([FromQuery] SRTPolizasGetAllQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("Acotado")]
    [ProducesResponseType(typeof(IReadOnlyList<SRTPolizaAcotadoVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAcotadoAsync([FromQuery] SRTPolizasGetAllAcotadoQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpPut("{id}/AsignarComercializadorAsociado")]
    [ProducesResponseType(typeof(SRTPolizaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(SRTPolizaVm), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AsignarModalidadAsync(int id, [FromBody] SRTPolizaAsignarComercializadorAsociadoCommand command)
    {
        command.Interno = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}
