using api.Controllers;
using core.Features.SRTAsociados;
using core.Features.SRTAsociados.Commands.Baja;
using core.Features.SRTAsociados.Commands.Create;
using core.Features.SRTAsociados.Commands.Reactivar;
using core.Features.SRTAsociados.Commands.Update;
using core.Features.SRTComercializadorAsociados.Queries.GetByComercializador;
using core.Features.SRTComercializadorAsociados.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class SRTComercializadoresAsociadosController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTComercializadoresAsociadosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("{id}", Name = "GetSRTComercializadorAsociadoById")]
    [ProducesResponseType(typeof(SRTComercializadorAsociadoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new SRTComercializadorAsociadosGetByIdQuery(id));

        return Ok(result);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<SRTComercializadorAsociadoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByComercializadorAsync([FromQuery] SRTComercializadorAsociadosGetByComercializadorQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(SRTComercializadorAsociadoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAsync([FromBody] SRTComercializadorAsociadosCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetSRTComercializadorAsociadoById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(SRTComercializadorAsociadoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] SRTComercializadorAsociadosUpdateCommand command)
    {
        command.Id = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("{id}/Baja")]
    [ProducesResponseType(typeof(SRTComercializadorAsociadoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> BajaAsync(int id)
    {
        var command = new SRTComercializadorAsociadosBajaCommand { Id = id };
        return Ok(await _mediator.Send(command));
    }

    [HttpPut("{id}/Reactivar")]
    [ProducesResponseType(typeof(SRTComercializadorAsociadoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ReactivarAsync(int id)
    {
        var command = new SRTComercializadorAsociadosReactivarCommand { Id = id };
        return Ok(await _mediator.Send(command));
    }
}
