using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace api.Controllers;

public class VPeriodosEmpleadorCuentaCorrienteController : BaseApiController
{
    //private readonly IGenericRepository<VPeriodosEmpleadorCuentaCorriente> _repository;
    //private readonly IMapper _mapper;
    //public const string RolesAdmitidos = "Administrador,Empleador,Comercializador";

    //public class Parameters : BaseSpecificationParameters<VPeriodosEmpleadorCuentaCorriente>
    //{
    //    public override ISpecification<VPeriodosEmpleadorCuentaCorriente>.OrderDetails StringToOrderDetails(string str)
    //    {
    //        return new()
    //        {
    //            Descending = str.StartsWith("-"),
    //            By = r => r.Periodo
    //        };
    //    }
    //}

    //public VPeriodosEmpleadorCuentaCorrienteController(IGenericRepository<VPeriodosEmpleadorCuentaCorriente> repository, IMapper mapper)
    //{
    //    _repository = repository;
    //    _mapper = mapper;
    //}

    //[Authorize(Roles = RolesAdmitidos)]
    //[HttpGet]
    //public async Task<ActionResult<IReadOnlyList<VPeriodosEmpleadorCuentaCorrienteDTO>>> ListarTodos([FromQuery] Parameters parameters)
    //{
    //    string rol = HttpContext.User?.Claims?.FirstOrDefault(x => x.Type == ClaimTypes.Role)?.Value;

    //    var lista = await _repository.ListarTodosConSpec(new BaseSpecification<VPeriodosEmpleadorCuentaCorriente>(parameters));

    //    return Ok(_mapper.Map<IReadOnlyList<VPeriodosEmpleadorCuentaCorriente>, IReadOnlyList<VPeriodosEmpleadorCuentaCorrienteDTO>>(lista));
    //}
}
