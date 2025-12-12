using APIArt.logic.Features.Paises.Queries;
using APIArt.logic.Features.Paises.Queries.GetAll;
using APIArt.logic.Features.Paises.Queries.GetByCodigo;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class PaisesController : BaseApiController
{
    private readonly IMediator _mediator;

    public PaisesController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllAsync()
    {
        var result = await _mediator.Send(new PaisesGetAllQuery());
        return Ok(result);
    }

    [HttpGet("{codigo}")]
    public async Task<IActionResult> GetByCodigoAsync(int codigo)
    {
        var result = await _mediator.Send(new PaisesGetByCodigoQuery(codigo));
        return Ok(result);
    }
}
