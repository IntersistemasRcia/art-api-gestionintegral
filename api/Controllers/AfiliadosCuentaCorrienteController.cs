using api.Errors;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.AfiliadosCuentaCorriente.Specs;
using core.Models;
using core.Vms;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace api.Controllers;

public class AfiliadosCuentaCorrienteController : BaseApiController
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    public const string RolesAdmitidos = "Administrador,Empleador";

    public AfiliadosCuentaCorrienteController(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    //[Authorize(Roles = RolesAdmitidos)]
    [HttpGet]
    public async Task<IActionResult> ListarTodos([FromQuery] AfiliadosCuentaCorrienteParameters par)
    {        
        AfiliadosCuentaCorrienteParameters parameters = new AfiliadosCuentaCorrienteParameters
        {
            CUIT = par.CUIT,
            Periodo = par.Periodo,
        };

        var spec = new AfiliadoCuentaCorrienteSpecs(parameters);
        var list = await _unitOfWork.Repository<AfiliadoCuentaCorriente>().GetAllAsync(spec);

        return Ok(_mapper.Map<IReadOnlyList<AfiliadoCuentaCorriente>, IReadOnlyList<AfiliadoCuentaCorrienteVm>>(list));
    }

    [Authorize(Roles = RolesAdmitidos)]
    [HttpGet("{pId}")]
    public async Task<ActionResult<AfiliadoCuentaCorrienteVm>> ObtenerPorId(int pId)
    {
        var afiliadoCtaCte = await _unitOfWork.Repository<AfiliadoCuentaCorriente>().GetFirstOrDefaultAsync(pId);

        if (afiliadoCtaCte == null)
        {
            throw new NotFoundException("No se encontró el afiliado en cuenta corriente con el ID especificado");
        }

        return _mapper.Map<AfiliadoCuentaCorriente, AfiliadoCuentaCorrienteVm>(afiliadoCtaCte);
    }
}
