using APIArt.core.Features.RefEmpleadores;
using APIArt.core.Features.RefEmpleadores.Queries.GetAll;
using APIArt.core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class RefEmpleadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public RefEmpleadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RefEmpleadorVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new RefEmpleadoresGetAllQuery());

        return Ok(result);
    }
}
