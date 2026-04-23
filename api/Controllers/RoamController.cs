using core.Vms;
using core.Features.ROAM.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace api.Controllers;

public class RoamController : BaseApiController
{
    private readonly IMediator _mediator;

    public RoamController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<RoamVm>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new RoamGetAllQuery());

        return Ok(result);
    }
}
