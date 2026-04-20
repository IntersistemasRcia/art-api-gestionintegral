using core.Features.SRTLocalidades.Queries.GetByProvincia;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class SRTLocalidadesController : BaseApiController
{
    private readonly IMediator _mediator;

    public SRTLocalidadesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetLocalidadesProvinciaAsync([FromQuery] int provinciaId)
    {
        var result = await _mediator.Send(new SRTLocalidadesGetByProvinciaQuery { ProvinciaId = provinciaId });
        return Ok(result);
    }
}
