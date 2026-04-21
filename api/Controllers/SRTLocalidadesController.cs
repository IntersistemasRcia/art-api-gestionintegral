using core.Features.SRTLocalidades.Queries.GetByProvincia;
using core.Features.SRTLocalidades.Queries.GetById;
using core.Features.SRTLocalidades.Queries.GetByCodigo;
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

    [HttpGet("{id}")]
    public async Task<IActionResult> GetLocalidadByIdAsync(int id)
    {
        var result = await _mediator.Send(new SRTLocalidadesGetByIdQuery { Id = id });
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }

    [HttpGet("codigo/{codigo}")]
    public async Task<IActionResult> GetLocalidadByCodigoAsync(string codigo)
    {
        var result = await _mediator.Send(new SRTLocalidadesGetByCodigoQuery { Codigo = codigo });
        if (result == null)
        {
            return NotFound();
        }
        return Ok(result);
    }
}
