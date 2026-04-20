using core.Features.SRTProvincias.Queries.GetAll;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class SRTProvinciasController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTProvinciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetProvinciasAsync()
    {
        var result = await _mediator.Send(new SRTProvinciasGetAllQuery());
        return Ok(result);
    }
}
