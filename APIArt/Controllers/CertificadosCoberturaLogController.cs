using APIArt.core.Vms;
using APIArt.logic.Features.CertificadosCoberturaLog.Commands.Create;
using APIArt.logic.Features.CertificadosCoberturaLog.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class CertificadosCoberturaLogController : BaseApiController
{
    private readonly IMediator _mediator;

    public CertificadosCoberturaLogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CertificadoCoberturaLogVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] long? cuit)
    {
        var query = new CertificadosCoberturaLogGetAllQuery { Cuit = cuit };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CertificadoCoberturaLogVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CertificadoCoberturaLogVm>> CreateAsync([FromBody] CertificadoCoberturaLogCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetAllAsync), new { cuit = result.CuitEmpleador }, result);
    }
}
