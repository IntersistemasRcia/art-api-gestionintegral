using APIArt.core.Contracts;
using APIArt.core.Models.CertificadosCoberturaLog;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.CertificadosCoberturaLog.Queries.GetAll;

public class CertificadosCoberturaLogGetAllHandler : IRequestHandler<CertificadosCoberturaLogGetAllQuery, IReadOnlyCollection<CertificadoCoberturaLogVm>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CertificadosCoberturaLogGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<CertificadoCoberturaLogVm>> Handle(CertificadosCoberturaLogGetAllQuery request, CancellationToken cancellationToken)
    {
        IReadOnlyList<CertificadoCoberturaLog> list;

        if (request.Cuit.HasValue)
        {
            list = await _unitOfWork.Repository<CertificadoCoberturaLog>()
                .GetAllAsync(x => x.CuitEmpleador == request.Cuit.Value && x.DeletedAt == null);
        }
        else
        {
            list = await _unitOfWork.Repository<CertificadoCoberturaLog>()
                .GetAllAsync(x => x.DeletedAt == null);
        }

        var orderedList = list.OrderByDescending(x => x.FechaHora).ToList();

        return _mapper.Map<IReadOnlyCollection<CertificadoCoberturaLogVm>>(orderedList);
    }
}
