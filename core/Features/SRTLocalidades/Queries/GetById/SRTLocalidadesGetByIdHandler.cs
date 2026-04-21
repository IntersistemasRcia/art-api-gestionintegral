using core.Contracts;
using core.Models;
using core.Vms;
using AutoMapper;
using Dapper;
using MediatR;

namespace core.Features.SRTLocalidades.Queries.GetById;

public class SRTLocalidadesGetByIdHandler : IRequestHandler<SRTLocalidadesGetByIdQuery, SRTLocalidadVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTLocalidadesGetByIdHandler(IMapper mapper, IUnitOfWork unitOfWork)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
    }

    public async Task<SRTLocalidadVm?> Handle(SRTLocalidadesGetByIdQuery request, CancellationToken cancellationToken)
    {
        var localidad = await _unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTLocalidad>(
            "SELECT * FROM SRTLocalidad WHERE Interno = @Id",
            new { request.Id });

        return _mapper.Map<SRTLocalidadVm?>(localidad);
    }
}
