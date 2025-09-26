using APIArt.logic.Features.Formularios.Queries.GetAll;
using APIArt.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class FormulariosController : BaseApiController
{
    private readonly IMediator mediator;

    public FormulariosController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FormularioVm>>> GetAllAsync()
    {
        var ret = await mediator.Send(new FormulariosGetAllQuery());

        return Ok(ret);
    }

    [HttpGet("{pId}")]
    public async Task<ActionResult<FormularioVm>> GetById(int pId)
    {
        //var formulario = await _formulariosRepository.ObtenerPorIdAsync(pId);

        return Ok();
    }

}
