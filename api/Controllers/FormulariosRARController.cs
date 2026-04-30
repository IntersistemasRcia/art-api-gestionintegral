using core.Models.FormulariosRAR;
using core.Vms;
using core.Features.FormulariosRAR.Commands.Create;
using core.Features.FormulariosRAR.Commands.Delete;
using core.Features.FormulariosRAR.Commands.Patch;
using core.Features.FormulariosRAR.Commands.Update;
using core.Features.FormulariosRAR.Queries.GetAll;
using core.Features.FormulariosRAR.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using core.Features.FormulariosRAR.Queries.GetBySpecs.v0;
using core.Features.FormulariosRAR.Queries.GetBySpecs.v1;

namespace api.Controllers;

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
    public async Task<ActionResult<Pagination<FormularioRARVm>>> GetBySpecsAsync([FromQuery] FormRARGetBySpecsQuery query)
    {
        var ret = await _mediator.Send(query);

        return Ok(ret);
    } 
   
    [HttpPost("GetBySpecs")]
    public async Task<ActionResult<Pagination<FormularioRARVm>>> GetBySpecsV1Async([FromBody] FormRARGetBySpecsV1Query query)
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
    [ProducesResponseType(typeof(FormularioRARVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<FormularioRARVm>> CreateAsync([FromBody] FormRARCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetFormularioRARById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [ProducesResponseType(typeof(FormularioRARVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FormularioRARVm>> UpdateAsync(int id, [FromBody] FormRARUpdateCommand command)
    {
        command.Interno = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(FormularioRARVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<FormularioRARVm>> PatchAsync(int id, [FromBody] JsonPatchDocument<FormularioRAR> patchDoc)
    {
        var command = new FormRARPatchCommand(id, patchDoc);
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(bool), StatusCodes.Status200OK)]   
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<bool>> DeleteAsync(int id)
    {
        var command = new FormRARDeleteCommand(id);
        return Ok(await _mediator.Send(command));
    }
}
