using core.Vms;
using core.Features.CertificadosCoberturaLog.Commands.Create;
using core.Features.CertificadosCoberturaLog.Queries.GetAll;
using core.Features.CertificadosCoberturaLog.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class CertificadosCoberturaLogController : BaseApiController
{
    private readonly IMediator _mediator;

    public CertificadosCoberturaLogController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<CertificadoCoberturaLogVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] long? cuit, int? pageIndex, int? pageSize, string? orderBy)
    {
        var query = new CertificadosCoberturaLogGetAllQuery { Cuit = cuit, PageIndex = pageIndex ?? 0, PageSize = pageSize ?? 0, OrderBy = orderBy };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetCertificadoCoberturaLogById")]
    [ProducesResponseType(typeof(CertificadoCoberturaLogVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new CertificadosCoberturaLogGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(CertificadoCoberturaLogVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<CertificadoCoberturaLogVm>> CreateAsync([FromBody] CertificadoCoberturaLogCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetCertificadoCoberturaLogById", new { id = result.Interno }, result);
    }
}
