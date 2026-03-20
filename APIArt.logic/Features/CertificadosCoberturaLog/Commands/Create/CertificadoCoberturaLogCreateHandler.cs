using APIArt.core.Contracts;
using APIArt.core.Models.CertificadosCoberturaLog;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.CertificadosCoberturaLog.Commands.Create;

public class CertificadoCoberturaLogCreateHandler : IRequestHandler<CertificadoCoberturaLogCreateCommand, CertificadoCoberturaLogVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public CertificadoCoberturaLogCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<CertificadoCoberturaLogVm> Handle(CertificadoCoberturaLogCreateCommand request, CancellationToken cancellationToken)
    {
        var record = new CertificadoCoberturaLog
        {
            CuitEmpleador = request.Cuit,
            Poliza = request.Poliza,
            RazonSocial = request.RazonSocial,
            Destinatario = request.Destinatario,
            TipoCertificado = request.TipoCertificado,
            FechaHora = DateTime.Now,
        };

        await _unitOfWork.Repository<CertificadoCoberturaLog>().AddAsync(record, true);

        return _mapper.Map<CertificadoCoberturaLogVm>(record);
    }
}
