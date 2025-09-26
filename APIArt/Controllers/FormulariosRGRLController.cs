using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace APIArt.Controllers;

public class FormulariosRGRLController : BaseApiController
{
    private readonly Mediator mediator;

    public FormulariosRGRLController(Mediator mediator)
    {
        this.mediator = mediator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FormularioRGRLVm>>> ListarTodos()
    {
        var formularios = await _formulariosRepository.ListarTodosAsync();

        return Ok(formularios);
    }

    [HttpGet("{pId}")]
    public async Task<ActionResult<Formularios>> ObtenerPorId(int pId)
    {
        var formulario = await _formulariosRepository.ObtenerPorIdAsync(pId);

        return Ok(formulario);
    }

}
