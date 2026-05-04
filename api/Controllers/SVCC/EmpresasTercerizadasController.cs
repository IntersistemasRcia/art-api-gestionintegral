using core.Features.EmpresasTercerizadas.Commands.Create;
using core.Features.EmpresasTercerizadas.Commands.Delete;
using core.Features.EmpresasTercerizadas.Commands.Update;
using core.Features.EmpresasTercerizadas.Queries.GetAll;
using core.Features.EmpresasTercerizadas.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.SVCC;

[Route("api/SVCC/[controller]")]
public class EmpresasTercerizadasController : BaseApiController
{
    public const string ROLES_ADMITIDOS =
        "Administrador,Empleador,AdministradorEmpleador,Comercializador,OrganizadorComercializador,GrupoOrganizador,SeguridadEHigiene";

    private readonly IMediator _mediator;

    public EmpresasTercerizadasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(Pagination<EmpresaTercerizadaVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] EmpresasTercerizadasGetAllQuery query)
    {
        if (query.Cuit <= 0)
            query.Cuit = GetCuitFromClaims();

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetEmpresaTercerizadaById")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EmpresaTercerizadaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new EmpresaTercerizadaGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EmpresaTercerizadaVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<EmpresaTercerizadaVm>> CreateAsync([FromBody] EmpresaTercerizadaCreateCommand command)
    {
        if (command.Cuit <= 0)
            command.Cuit = GetCuitFromClaims();

        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetEmpresaTercerizadaById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EmpresaTercerizadaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] EmpresaTercerizadaUpdateCommand command)
    {
        command.Id = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(EmpresaTercerizadaVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _mediator.Send(new EmpresaTercerizadaDeleteCommand(id));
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
