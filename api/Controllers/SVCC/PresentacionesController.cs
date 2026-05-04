using core.Features.Presentaciones.Commands.Create;
using core.Features.Presentaciones.Commands.Finalize;
using core.Features.Presentaciones.Commands.GetConstancia;
using core.Features.Presentaciones.Queries.GetAll;
using core.Features.Presentaciones.Queries.GetById;
using core.Features.Presentaciones.Queries.GetLatest;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers.SVCC;

[Route("api/SVCC/[controller]")]
public class PresentacionesController : BaseApiController
{
    public const string ROLES_ADMITIDOS =
        "Administrador,Empleador,AdministradorEmpleador,Comercializador,OrganizadorComercializador,GrupoOrganizador,SeguridadEHigiene";

    private readonly IMediator _mediator;

    public PresentacionesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(Pagination<PresentacionVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] PresentacionesGetAllQuery query)
    {
        if (query.EmpleadorCuit == null || query.EmpleadorCuit.Count == 0)
            query.EmpleadorCuit = new List<double?> { GetCuitFromClaims() };

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetPresentacionById")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(PresentacionVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new PresentacionGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpGet("Ultima")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(PresentacionVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetLatestAsync([FromQuery] double? empleadorCuit)
    {
        var cuit = empleadorCuit ?? GetCuitFromClaims();

        if (cuit <= 0)
            return BadRequest("EmpleadorCuit is required");

        var result = await _mediator.Send(new PresentacionGetLatestQuery(cuit));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost("Nueva")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(PresentacionVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PresentacionVm>> CreateAsync([FromBody] PresentacionCreateCommand command)
    {
        if (command.EmpleadorCuit <= 0)
            command.EmpleadorCuit = GetCuitFromClaims();

        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetPresentacionById", new { id = result.Interno }, result);
    }

    [HttpPut("Finaliza")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(PresentacionVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> FinalizeAsync([FromBody] PresentacionFinalizeCommand command)
    {
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet("Constancia/{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetConstanciaAsync(int id)
    {
        var result = await _mediator.Send(new PresentacionGetConstanciaCommand(id));
        return File(result, "application/pdf", "constancia.pdf");
    }

    private double GetCuitFromClaims()
    {
        var claimValue = HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == "username")?.Value;

        if (!string.IsNullOrWhiteSpace(claimValue) && double.TryParse(claimValue.Trim(), out var cuit))
            return cuit;

        return 0;
    }
}
