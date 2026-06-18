using AutoMapper;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class VEmpleadorSiniestrosInstanciasController : BaseApiController
{
    private readonly IGenericRepository<VSiniestrosEmpleadorInstancias> _vEmpleadorSiniestrosInstanciasRepository;
    private readonly IMapper _mapper;
    public const string RolesAdmitidos = "Administrador,Empleador";

    public VEmpleadorSiniestrosInstanciasController(IGenericRepository<VSiniestrosEmpleadorInstancias> vEmpleadorSiniestrosInstanciasRepository, IMapper mapper)
    {
        _vEmpleadorSiniestrosInstanciasRepository = vEmpleadorSiniestrosInstanciasRepository;
        _mapper = mapper;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<VSiniestrosEmpleadorInstanciasDTO>>> ObtenerInstanciasPorDenunciaNro([FromQuery] VEmpleadorSiniestrosInstanciasParameters par)
    {

        VEmpleadorSiniestrosInstanciasParameters parameters = new VEmpleadorSiniestrosInstanciasParameters
        {
            Denuncia = par.Denuncia,
        };

        var spec = new VEmpleadorSiniestrosInstanciasConSpecs(parameters);
        var list = await _vEmpleadorSiniestrosInstanciasRepository.ListarTodosConSpec(spec);

        return Ok(_mapper.Map<IReadOnlyList<VSiniestrosEmpleadorInstancias>, IReadOnlyList<VSiniestrosEmpleadorInstanciasDTO>>(list));
    }

}
