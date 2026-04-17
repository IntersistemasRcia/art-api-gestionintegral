using core.Contracts;
using core.Features.SRTAsociados;
using core.Models.SRT;
using AutoMapper;
using MediatR;

namespace core.Features.SRTComercializadorAsociados.Queries.GetById;

public class SRTComercializadorAsociadosGetByIdHandler : IRequestHandler<SRTComercializadorAsociadosGetByIdQuery, SRTComercializadorAsociadoResponse?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public SRTComercializadorAsociadosGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<SRTComercializadorAsociadoResponse?> Handle(SRTComercializadorAsociadosGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<SRTComercializadorAsociado>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id && x.DeletedAt == null);

        if (record == null)
            return null;

        return _mapper.Map<SRTComercializadorAsociadoResponse>(record);
    }
}
