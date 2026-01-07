using APIArt.core.Vms;
using APIArt.logic.Features.Denuncias.Commands.Create;
using APIArt.logic.Features.Denuncias.Commands.Patch;
using APIArt.logic.Features.Denuncias.Queries.GetAll;
using APIArt.logic.Features.Denuncias.Queries.GetById;
using ArtApiGestionIntegral.logic.Features.Denuncias.Commands.Update;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class DenunciasController : BaseApiController
{
    IMediator _mediator;

    public DenunciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<Pagination<DenunciaVm>>> GetAllAsync([FromQuery] DenunciasGetAllQuery query)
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
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<DenunciaVm>> CreateAsync([FromBody] DenunciaCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetDenunciaById", new { id = result.Interno }, result);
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