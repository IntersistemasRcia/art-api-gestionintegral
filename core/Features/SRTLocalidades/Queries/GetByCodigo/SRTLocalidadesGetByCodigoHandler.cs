using core.Contracts;
using core.Models;
using core.Vms;
using AutoMapper;
using Dapper;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetByCodigo;

public class SRTLocalidadesGetByCodigoHandler : IRequestHandler<SRTLocalidadesGetByCodigoQuery, SRTLocalidadVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTLocalidadesGetByCodigoHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<SRTLocalidadVm?> Handle(SRTLocalidadesGetByCodigoQuery request, CancellationToken cancellationToken)
    {
        var localidad = await _unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTLocalidad>(
            "SELECT * FROM SRTLocalidad WHERE Codigo = @Codigo",
            new { request.Codigo });

        return _mapper.Map<SRTLocalidadVm?>(localidad);
    }
}
