using core.Features.EstablecimientosDeclarados.Commands.Create;
using core.Features.EstablecimientosDeclarados.Commands.Delete;
using core.Features.EstablecimientosDeclarados.Commands.Update;
using core.Features.EstablecimientosDeclarados.Queries.GetAll;
using core.Features.EstablecimientosDeclarados.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.SVCC;

[Route("api/SVCC/[controller]")]
public class EstablecimientosDeclaradosController : BaseApiController
{
    public const string ROLES_ADMITIDOS =
        "Administrador,Empleador,AdministradorEmpleador,Comercializador,OrganizadorComercializador,GrupoOrganizador,SeguridadEHigiene";

    private readonly IMediator _mediator;

    public EstablecimientosDeclaradosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(Pagination<EstablecimientoDeclaradoVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] EstablecimientosDeclaradosGetAllQuery query)
    {
        if (query.Cuit <= 0)
            query.Cuit = GetCuitFromClaims();

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetEstablecimientoDeclaradoById")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EstablecimientoDeclaradoVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new EstablecimientoDeclaradoGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EstablecimientoDeclaradoVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EstablecimientoDeclaradoVm>> CreateAsync([FromBody] EstablecimientoDeclaradoCreateCommand command)
    {
        if (command.Cuit <= 0)
            command.Cuit = GetCuitFromClaims();

        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetEstablecimientoDeclaradoById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EstablecimientoDeclaradoVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] EstablecimientoDeclaradoUpdateCommand command)
    {
        command.Id = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EstablecimientoDeclaradoVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _mediator.Send(new EstablecimientoDeclaradoDeleteCommand(id));
        return Ok(result);
    }

    private double GetCuitFromClaims()
    {
        var claimValue = HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == "username")?.Value;

        if (!string.IsNullOrWhiteSpace(claimValue) && double.TryParse(claimValue.Trim(), out var cuit))
            return cuit;

        return 0;
    }
}
