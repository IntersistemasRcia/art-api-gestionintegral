using APIArt.core.Models.FormulariosRGRL;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Commands.Create;
using APIArt.logic.Features.FormulariosRGRL.Commands.Delete;
using APIArt.logic.Features.FormulariosRGRL.Commands.Patch;
using APIArt.logic.Features.FormulariosRGRL.Commands.Update;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetAll;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using System.Net;

namespace APIArt.Controllers;

public class FormulariosRGRLController : BaseApiController
{
    IMediator _mediator;

    public FormulariosRGRLController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FormularioRGRLVm>>> GetAllAsync()
    {
        var ret = await _mediator.Send(new FormRGRLGetAllQuery());

        return Ok(ret);
    }

    [HttpGet("CUIT/{cuit}")]
    public async Task<ActionResult<IReadOnlyList<FormularioRGRLVm>>> GetByCUITAsync(double cuit)
    {
        var ret = await _mediator.Send(new FormRGRLGetByCUITQuery(cuit));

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
