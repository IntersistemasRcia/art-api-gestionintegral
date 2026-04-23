using core.Contracts;
using core.Models.CertificadosCoberturaLog;
using core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.CertificadosCoberturaLog.Queries.GetById;

public class CertificadosCoberturaLogGetByIdHandler : IRequestHandler<CertificadosCoberturaLogGetByIdQuery, CertificadoCoberturaLogVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CertificadosCoberturaLogGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CertificadoCoberturaLogVm?> Handle(CertificadosCoberturaLogGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await _unitOfWork.Repository<CertificadoCoberturaLog>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id && x.DeletedAt == null);

        if (record == null)
            return null;

        return _mapper.Map<CertificadoCoberturaLogVm>(record);
    }
}
