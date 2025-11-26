using APIArt.core.Vms;
using APIArt.logic.Features.Prestadores.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class PrestadoresController : BaseApiController
{
    private readonly IMediator _mediator;

    public PrestadoresController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet("RazonSocial")]
    [ProducesResponseType(typeof(IReadOnlyList<PrestadorVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetByRazonSocialAsync([FromQuery] PrestadoresGetByRazonSocialQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
