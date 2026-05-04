using core.Features.Trabajadores.Commands.Create;
using core.Features.Trabajadores.Commands.Delete;
using core.Features.Trabajadores.Commands.Update;
using core.Features.Trabajadores.Queries.GetAll;
using core.Features.Trabajadores.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.SVCC;

[Route("api/SVCC/[controller]")]
[ApiController]
public class TrabajadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public const string ROLES_ADMITIDOS = "Administrador,Empleador,AdministradorEmpleador,Comercializador,OrganizadorComercializador,GrupoOrganizador,SeguridadEHigiene";

    public TrabajadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    /// <summary>
    /// Get all workers for a presentation with pagination
    /// </summary>
    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(Pagination<TrabajadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetAllAsync([FromQuery] TrabajadoresGetAllQuery query)
    {
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Get worker by ID
    /// </summary>
    [HttpGet("{id}", Name = "GetTrabajadorById")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(TrabajadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new TrabajadorGetByIdQuery(id));
        if (result == null)
            return NotFound();

        return Ok(result);
    }

    /// <summary>
    /// Create a new worker
    /// </summary>
    [HttpPost]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(TrabajadorVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<TrabajadorVm>> CreateAsync([FromBody] TrabajadorCreateCommand command)
    {
        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetTrabajadorById", new { id = result.Interno }, result);
    }

    /// <summary>
    /// Update an existing worker
    /// </summary>
    [HttpPut("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(TrabajadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] TrabajadorUpdateCommand command)
    {
        command.Id = id;
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Delete a worker
    /// </summary>
    [HttpDelete("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(TrabajadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _mediator.Send(new TrabajadorDeleteCommand(id));
        return Ok(result);
    }
}
