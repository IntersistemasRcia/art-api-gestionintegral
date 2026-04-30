using core.Models.FormulariosRGRL;
using core.Vms;
using core.Features.FormulariosRGRL.Commands.Create;
using core.Features.FormulariosRGRL.Commands.Delete;
using core.Features.FormulariosRGRL.Commands.Patch;
using core.Features.FormulariosRGRL.Commands.Update;
using core.Features.FormulariosRGRL.Queries.GetAll;
using core.Features.FormulariosRGRL.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v0;
using core.Features.FormulariosRGRL.Queries.GetBySpecs.v1;

namespace api.Controllers;

public class FormulariosRGRLController : BaseApiController
{
    IMediator _mediator;

    public FormulariosRGRLController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<Pagination<FormularioRGRLVm>>> GetBySpecAsync([FromQuery] FormRGRLGetBySpecsQuery query)
    {
        var ret = await _mediator.Send(query);

        return Ok(ret);
    }

    [HttpPost("GetBySpecs")]
    public async Task<ActionResult<Pagination<FormularioRGRLVm>>> GetBySpecV1Async([FromBody] FormRGRLGetBySpecsV1Query query)
    {
        var ret = await _mediator.Send(query);

        return Ok(ret);
    }

    [HttpGet("{id}", Name = "GetFormularioRGRLById")]
    public async Task<ActionResult<FormularioRGRLVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new FormRGRLGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    public async Task<ActionResult<FormularioRGRLVm>> CreateAsync([FromBody]FormRGRLCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetFormularioRGRLById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<FormularioRGRLVm>> UpdateAsync(int id, [FromBody] FormRGRLUpdateCommand command)
    {
        command.Interno = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<FormularioRGRLVm>> PatchAsync(int id, [FromBody] JsonPatchDocument<RespuestaFormulario> patchDoc)
    {
        var command = new FormRGRLPatchCommand(id, patchDoc);
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<bool>> DeleteAsync(int id)
    {
        var command = new FormRGRLDeleteCommand(id);
        return Ok(await _mediator.Send(command));
    }
}
