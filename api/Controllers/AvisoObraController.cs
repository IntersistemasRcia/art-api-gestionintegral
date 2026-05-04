using core.Features.AvisosObra.Commands.Create;
using core.Features.AvisosObra.Commands.Delete;
using core.Features.AvisosObra.Commands.Update;
using core.Features.AvisosObra.Queries.GetAll;
using core.Features.AvisosObra.Queries.GetById;
using core.Features.AvisosObra.Queries.GetUltimos;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.Controllers;

public class AvisoObraController : BaseApiController
{
    public const string ROLES_ADMITIDOS = "Empleador";

    private readonly IMediator _mediator;

    public AvisoObraController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(IReadOnlyList<AvisoObraVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync([FromQuery] AvisosObraGetAllQuery query)
    {
        if (query.Cuit <= 0)
            query.Cuit = GetCuitFromClaims();

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpPost("ultimos")]
    [ProducesResponseType(typeof(IReadOnlyList<AvisoObraVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUltimosAsync([FromBody] AvisosObraGetUltimosQuery query)
    {
        if (query.Cuits is null || query.Cuits.Length == 0)
        {
            var cuit = GetCuitFromClaims();
            if (cuit > 0)
                query.Cuits = [cuit];
        }

        if (query.Cuits is null || query.Cuits.Length == 0 || query.Cuits.Any(c => c <= 0))
            return BadRequest("CUIT inválido o no provisto");

        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}", Name = "GetAvisoObraById")]
    [ProducesResponseType(typeof(AvisoObraVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new AvisoObraGetByIdQuery(id));

        if (result == null)
            return NotFound();

        return Ok(result);
    }

    [HttpPost]
    [ProducesResponseType(typeof(AvisoObraVm), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<AvisoObraVm>> CreateAsync([FromBody] AvisoObraCreateCommand command)
    {
        if (command.EmpleadorCUIT <= 0)
            command.EmpleadorCUIT = GetCuitFromClaims();

        command.EmpleadorRazonSocial ??= HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == "name")?.Value;

        var result = await _mediator.Send(command);
        return CreatedAtRoute("GetAvisoObraById", new { id = result.Interno }, result);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(AvisoObraVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateAsync(int id, [FromBody] AvisoObraUpdateCommand command)
    {
        command.Interno = id;
        return Ok(await _mediator.Send(command));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = ROLES_ADMITIDOS)]
    [ProducesResponseType(typeof(AvisoObraVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var result = await _mediator.Send(new AvisoObraDeleteCommand(id));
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
