using APIArt.logic.Features.Paises.Queries;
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
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new PaisesGetAllQuery());
        return Ok(result);
    }
}
