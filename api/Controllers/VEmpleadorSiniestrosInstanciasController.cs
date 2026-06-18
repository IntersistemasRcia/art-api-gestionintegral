using core.Features.VEmpleadorSiniestrosInstancias.Queries.GetByDenuncia;
using core.Vms;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class VEmpleadorSiniestrosInstanciasController : BaseApiController
{
    private readonly IMediator _mediator;
    public const string RolesAdmitidos = "Administrador,Empleador";

    public VEmpleadorSiniestrosInstanciasController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<IReadOnlyList<VSiniestrosEmpleadorInstanciaVm>>> ObtenerInstanciasPorDenunciaNro([FromQuery] double denunciaNro)
    {
        var query = new VEmpleadorSiniestrosInstanciasGetByDenunciaQuery { DenunciaNro = denunciaNro };
        var result = await _mediator.Send(query);

        return Ok(result);
    }

}
