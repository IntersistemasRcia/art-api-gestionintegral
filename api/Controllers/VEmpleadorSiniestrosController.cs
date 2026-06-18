using api.Errors;
using core.Features.VEmpleadorSiniestros.Queries.GetAll;
using core.Features.VEmpleadorSiniestros.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class VEmpleadorSiniestrosController : BaseApiController
{
    private readonly IMediator _mediator;

    public VEmpleadorSiniestrosController(IMediator mediator)
    {
        _mediator = mediator;
    }


    //[Authorize(Roles = RolesAdmitidos)]
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VSiniestrosEmpleadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<VSiniestrosEmpleadorVm>>> ListarTodos([FromQuery] long cuit)
    {        
        var query = new VEmpleadorSiniestrosGetAllQuery { CUIT = cuit };
        var result = await _mediator.Send(query);

        return Ok(result);
    }


    //[Authorize(Roles = RolesAdmitidos)]
    [HttpGet("{pId}")]
    [ProducesResponseType(typeof(VSiniestrosEmpleadorVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<VSiniestrosEmpleadorVm>> ObtenerPorId(int pId)
    {
        try
        {
            var query = new VEmpleadorSiniestrosGetByIdQuery { Id = pId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new CodeErrorResponse(404, "No existe la póliza"));
        }
    }
}
