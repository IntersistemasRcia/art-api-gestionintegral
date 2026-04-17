using api.Controllers;
using core.Vms;
using ArtApiGestionIntegral.core.Vms;
using core.Features.AfipTransferencias.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace ArtApiGestionIntegral.Controllers;

public class AfipTransferenciasController : BaseApiController
{
    private readonly IMediator _mediator;

    public AfipTransferenciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(Pagination<AfipTransferenciaVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync([FromQuery] AfipTransferenciasGetAllQuery query)
    {
        var result = await _mediator.Send(query);

        return Ok(result);
    }
}
