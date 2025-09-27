using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRGRL.Commands.Create;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetAll;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetByCUIT;
using APIArt.logic.Features.FormulariosRGRL.Queries.GetById;
using MediatR;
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
        var ret = await _mediator.Send(new FormulariosRGRLGetAllQuery());

        return Ok(ret);
    }

    [HttpGet("CUIT/{cuit}")]
    public async Task<ActionResult<IReadOnlyList<FormularioRGRLVm>>> GetByCUITAsync(double cuit)
    {
        var ret = await _mediator.Send(new FormulariosRGRLGetByCUITQuery(cuit));

        return Ok(ret);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FormularioRGRLVm>> GetByIdAsync(int id)
    {
        var ret = await _mediator.Send(new FormulariosRGRLGetByIdQuery(id));

        return Ok(ret);
    }

    [HttpPost]
    public async Task<ActionResult<FormularioRGRLVm>> CreateAsync([FromBody]FormulariosRGRLCreateCommand command)
    {
        return CreatedAtAction(nameof(CreateAsync), await _mediator.Send(command));
    }
}
