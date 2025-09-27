using APIArt.logic.Features.Formularios.Queries.GetAll;
using APIArt.core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class TiposFormulariosRGRLController : BaseApiController
{
    private readonly IMediator mediator;

    public TiposFormulariosRGRLController(IMediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TipoFormularioRGRLVm>>> GetAllAsync()
    {
        var ret = await mediator.Send(new TiposFormulariosRGRLGetAllQuery());

        return Ok(ret);
    }

    [HttpGet("{pId}")]
    public async Task<ActionResult<TipoFormularioRGRLVm>> GetById(int pId)
    {
        //var formulario = await _formulariosRepository.ObtenerPorIdAsync(pId);

        return Ok();
    }

}
