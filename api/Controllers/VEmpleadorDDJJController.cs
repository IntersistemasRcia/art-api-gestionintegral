using core.Features.VEmpleadorDDJJ.Queries.GetAll;
using core.Features.VEmpleadorDDJJ.Queries.GetById;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class VEmpleadorDDJJController : BaseApiController
{
    private readonly IMediator _mediator;
    public const string RolesAdmitidos = "Administrador,Empleador";

    public VEmpleadorDDJJController(IMediator mediator)
    {
        _mediator = mediator;
    }

    //[Authorize(Roles = RolesAdmitidos)]
    [HttpPost]
    public async Task<ActionResult<Pagination<VEmpleadorDDJJVm>>> ListarTodos([FromBody] VEmpleadorDDJJGetAllQuery query)
    {        
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [Authorize(Roles = RolesAdmitidos)]
    [HttpGet("{id}")]
    public async Task<ActionResult<VEmpleadorDDJJVm>> ObtenerPorId(int id)
    {
        var query = new VEmpleadorDDJJGetByIdQuery(id);
        var result = await _mediator.Send(query);
        return Ok(result);
    }
}
