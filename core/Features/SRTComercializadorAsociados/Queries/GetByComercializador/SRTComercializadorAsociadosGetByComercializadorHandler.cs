using core.Contracts;
using core.Features.SRTAsociados;
using core.Helpers;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTComercializadorAsociados.Queries.GetByComercializador;

public class SRTComercializadorAsociadosGetByComercializadorHandler : IRequestHandler<SRTComercializadorAsociadosGetByComercializadorQuery, IReadOnlyList<SRTComercializadorAsociadoResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorAsociadosGetByComercializadorHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<SRTComercializadorAsociadoResponse>> Handle(SRTComercializadorAsociadosGetByComercializadorQuery request, CancellationToken cancellationToken)
    {
        var records = (await unitOfWork.Repository<SRTComercializadorAsociado>()
            .GetAllAsync(x => x.SRTComercializadorInterno == request.SRTComercializadorInterno))
            .RegistrosVigentesActivos();

        var result = mapper.Map<IReadOnlyList<SRTComercializadorAsociadoResponse>>(records);

        return result;
    }
}
