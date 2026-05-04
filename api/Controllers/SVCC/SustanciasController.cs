using core.Features.Sustancias.Commands.Create;
using core.Features.Sustancias.Commands.Delete;
using core.Features.Sustancias.Commands.Update;
using core.Features.Sustancias.Queries.GetAll;
using core.Features.Sustancias.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.SVCC;

[Route("api/SVCC/[controller]")]
public class SustanciasController : BaseApiController
{
    public const string ROLES_ADMITIDOS =
        "Administrador,Empleador,AdministradorEmpleador,Comercializador,OrganizadorComercializador,GrupoOrganizador,SeguridadEHigiene";

    private readonly IMediator _mediator;

    public SustanciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(Pagination<SustanciaVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] SustanciasGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetSustanciaById")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(SustanciaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new SustanciaGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(SustanciaVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<SustanciaVm>> CreateAsync([FromBody] SustanciaCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetSustanciaById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(SustanciaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] SustanciaUpdateCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        await _mediator.Send(new SustanciaDeleteCommand(id));
        return NoContent();
    }
}
