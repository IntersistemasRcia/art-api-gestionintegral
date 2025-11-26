using APIArt.core.Vms;
using APIArt.logic.Features.ObrasSociales.Queries;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class ObrasSocialesController : BaseApiController
{
    private readonly IMediator _mediator;

    public ObrasSocialesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ObraSocialVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new ObrasSocialesGetAllQuery());

        return Ok(result);
    }
}
