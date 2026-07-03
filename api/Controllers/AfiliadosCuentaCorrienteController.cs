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
    //public const string RolesAdmitidos = "Administrador,Empleador";
    private Dictionary<double, AfiliadoDato?> _empleador = new Dictionary<double, AfiliadoDato?>();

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

        var data = _mapper.Map<IReadOnlyList<AfiliadoCuentaCorriente>, IReadOnlyList<AfiliadoCuentaCorrienteVm>>(list);
        foreach (var item in data)
        {
            if (item.CUIL > 0)
            {
                if (_empleador.TryGetValue(item.CUIL, out var datosEnCache))
                {
                    item.NombreEmpleador = datosEnCache?.Nombre ?? string.Empty;
                    item.InternoAfiliadoDatos = datosEnCache?.Interno ?? 0;
                }
                else
                {
                    var afiliadoDatos = await _unitOfWork.Repository<AfiliadoDato>()
                        .GetFirstOrDefaultAsync(d => d.CUIL == item.CUIL);

                    _empleador[item.CUIL] = afiliadoDatos;

                    item.NombreEmpleador = afiliadoDatos?.Nombre ?? string.Empty;
                    item.InternoAfiliadoDatos = afiliadoDatos?.Interno ?? 0;
                }
            }
        }

        return Ok(data);
    }

    //[Authorize(Roles = RolesAdmitidos)]
    [HttpGet("{pId}")]
    public async Task<IActionResult> ObtenerPorId(int pId)
    {
        var afiliadoCtaCte = await _unitOfWork.Repository<AfiliadoCuentaCorriente>().GetFirstOrDefaultAsync(pId);

        if (afiliadoCtaCte == null)
        {
            throw new NotFoundException("No se encontró el afiliado en cuenta corriente con el ID especificado");
        }

        var data = _mapper.Map<AfiliadoCuentaCorriente, AfiliadoCuentaCorrienteVm>(afiliadoCtaCte);

        if (data.CUIL > 0)
        {
            if (_empleador.TryGetValue(data.CUIL, out var datosEnCache))
            {
                data.NombreEmpleador = datosEnCache?.Nombre;
                data.InternoAfiliadoDatos = datosEnCache?.Interno ?? 0;
            }
            else
            {
                var afiliadoDatos = await _unitOfWork.Repository<AfiliadoDato>()
                    .GetFirstOrDefaultAsync(d => d.CUIL == data.CUIL);

                _empleador[data.CUIL] = afiliadoDatos;

                data.NombreEmpleador = afiliadoDatos?.Nombre;
                data.InternoAfiliadoDatos = afiliadoDatos?.Interno ?? 0;
            }
        }

        return Ok(data);
    }
}
