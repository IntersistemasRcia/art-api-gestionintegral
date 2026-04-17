using core.Vms;
using core.Features.ObrasSociales.Queries;
using core.Features.ObrasSociales.Queries.GetAll;
using core.Features.ObrasSociales.Queries.GetById;
using core.Features.ObrasSociales.Queries.GetByRnos;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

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

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ObraSocialVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByIdAsync(int id)
    {
        var result = await _mediator.Send(new ObrasSocialesGetByIdQuery(id));

        return Ok(result);
    }

    [HttpGet("Rnos/{rnos}")]
    [ProducesResponseType(typeof(ObraSocialVm), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetByRnosAsync(double rnos)
    {
        var result = await _mediator.Send(new ObrasSocialesGetByRnosQuery(rnos));

        return Ok(result);
    }
}
