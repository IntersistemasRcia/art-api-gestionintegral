using core.Features.Empresas.Queries.GetAll;
using core.Vms;
using core.Features.Empresas.Commands.ParametroUpdate;
using core.Features.Empresas.Queries.GetByCUIT;
using core.Features.Empresas.Queries.GetById;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class EmpresasController : BaseApiController
{
    private readonly IMediator _mediator;

    public EmpresasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<EmpresaConEstadisticasVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new EmpresasGetAllQuery());

        return Ok(result);
    }

    [HttpGet("CUIT")]
    [ProducesResponseType(typeof(EmpresaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByCUITAsync([FromQuery] EmpresasGetByCUITQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(EmpresaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync([FromRoute] int id)
    {
        var result = await _mediator.Send(new EmpresasGetByIdQuery(id));

        return Ok(result);
    }

    [HttpPut("{id}/Parametro")]
    [ProducesResponseType(typeof(EmpresaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateParametro(int id, [FromBody] EmpresaParametroUpdateBody body)
        => Ok(await _mediator.Send(new EmpresaParametroUpdateCommandBuilder(body).WithEmpresaId(id).Build()));
}
