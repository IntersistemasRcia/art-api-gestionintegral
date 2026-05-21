using core.Vms;
using core.Features.Denuncias.Commands.Create;
using core.Features.Denuncias.Commands.Patch;
using core.Features.Denuncias.Queries.GetAll;
using core.Features.Denuncias.Queries.GetById;
using core.Features.Denuncias.Queries.GetDenunciaEvolucionId;
using core.Features.Denuncias.Queries.GetDenunciasEvoluciones;
using core.Features.Denuncias.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using core.Features.Denuncias.Commands.CreateDenunciaEvolucion;
using ArtApiGestionIntegral.core.Vms;

namespace api.Controllers;

public class DenunciasController : BaseApiController
{
    IMediator _mediator;

    public DenunciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost("GetBySpecs")]
    public async Task<ActionResult<Pagination<DenunciaVm>>> GetAllAsync([FromBody] DenunciasGetAllQuery query)
    {
        var ret = await _mediator.Send(query);

        return Ok(ret);
    }

    [HttpGet("{id}", Name = "GetDenunciaById")]
    public async Task<ActionResult<DenunciaVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new DenunciasGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    [ProducesResponseType(typeof(DenunciaVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DenunciaVm>> CreateAsync([FromBody] DenunciaCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetDenunciaById", new { id = result.Interno }, result);
    }

    [ProducesResponseType(typeof(DenunciaInstanciaVm), StatusCodes.Status200OK)]
    [HttpGet("{denunciaNro}/Evoluciones/{id}", Name = "GetDenunciaEvolucionById")]
    public async Task<IActionResult> GetDenunciaEvolucionByIdAsync(int denunciaNro, int id)
    {
        var ret = await _mediator.Send(new DenunciaEvolucionesIdQuery(id, denunciaNro));

        return Ok(ret);
    }

    [ProducesResponseType(typeof(IReadOnlyList<DenunciaInstanciaVm>), StatusCodes.Status200OK)]
    [HttpGet("{denunciaNro}/Evoluciones")]
    public async Task<IActionResult> GetDenunciaEvolucionesAsync(int denunciaNro, [FromQuery] DenunciaEvolucionesQuery query)
    {
        query.DenunciaNro = denunciaNro;
        var ret = await _mediator.Send(query);

        return Ok(ret);
    }

    [HttpPost("{id}/Evolucion")]
    [ProducesResponseType(typeof(DenunciaVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DenunciaVm>> CreateEvolucionAsync(int id, [FromBody] CreateDenunciaEvolucionCommand command)
    {
        command.Denuncia = id;
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetDenunciaEvolucionById", new { denunciaId = id, id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<DenunciaVm>> UpdateAsync(int id, [FromBody] DenunciaUpdateCommand command)
    {
        command.Interno = id;

        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpPatch]
    public async Task<ActionResult<DenunciaVm>> PatchAsync([FromBody] DenunciaPatchCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }
}