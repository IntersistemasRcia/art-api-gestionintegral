using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Commands.Create;
using APIArt.logic.Features.FormulariosRAR.Commands.Delete;
using APIArt.logic.Features.FormulariosRAR.Commands.Patch;
using APIArt.logic.Features.FormulariosRAR.Commands.Update;
using APIArt.logic.Features.FormulariosRAR.Queries.GetAll;
using APIArt.logic.Features.FormulariosRAR.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class FormulariosRARController : BaseApiController
{
    IMediator _mediator;

    public FormulariosRARController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[HttpGet]
    //public async Task<ActionResult<IReadOnlyList<FormularioRARVm>>> GetAllAsync()
    //{
    //    var ret = await _mediator.Send(new FormRARGetAllQuery());

    //    return Ok(ret);
    //}

    [HttpGet]
    public async Task<ActionResult<Pagination<FormularioRARVm>>> GetBySpecsAsync([FromQuery]FormRARGetBySpecsQuery query)
    {
        var ret = await _mediator.Send(query);

        return Ok(ret);
    }

    [HttpGet("{id}", Name = "GetFormularioRARById")]
    public async Task<ActionResult<FormularioRARVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new FormRARGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FormularioRARVm>> CreateAsync([FromBody] FormRARCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetFormularioRARById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FormularioRARVm>> UpdateAsync(int id, [FromBody] FormRARUpdateCommand command)
    {
        command.Interno = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FormularioRARVm>> PatchAsync(int id, [FromBody] JsonPatchDocument<FormularioRAR> patchDoc)
    {
        var command = new FormRARPatchCommand(id, patchDoc);
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(IReadOnlyList<AfiliadoVm>), StatusCodes.Status200OK)]   
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<bool>> DeleteAsync(int id)
    {
        var command = new FormRARDeleteCommand(id);
        return Ok(await _mediator.Send(command));
    }
}
