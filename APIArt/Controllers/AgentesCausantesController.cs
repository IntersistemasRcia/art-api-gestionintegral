using APIArt.core.Vms;
using APIArt.logic.Features.AgentesCausantes.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class AgentesCausantesController : BaseApiController
{
    private readonly IMediator _mediator;

    public AgentesCausantesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RefAgenteCausanteVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new AgentesCausantesGetAllQuery());

        return Ok(result);
    }
}
