using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.SRTAsociados;
using core.Models;
using core.Models.SRT;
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
        var records = await _unitOfWork.Repository<SRTComercializadorAsociado>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id && x.DeletedAt == null);

        if (records == null)
            throw new NotFoundException("No se encuentra Asociado");

        var data = _mapper.Map<SRTComercializadorAsociadoResponse>(records);

        switch (data.Tipo)
        {
            case "Organizador":

                var comercializadorOrganizador = await _unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(data.AsociadoId);
                if (comercializadorOrganizador != null)
                {
                    var referenteDatos = await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorOrganizador.CUIL);

                    data.Descripcion = comercializadorOrganizador.Observaciones;
                    data.Interno = comercializadorOrganizador.Interno;
                    data.CUIL = comercializadorOrganizador?.CUIL ?? 0;
                    data.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                }

                break;


            case "Grupo":
                var comercializadorGrupo = await _unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(data.AsociadoId);
                if (comercializadorGrupo != null)
                {
                    var referenteDatos = await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorGrupo.CUIL);

                    data.Descripcion = comercializadorGrupo.Descripcion;
                    data.Interno = comercializadorGrupo.Interno;
                    data.CUIL = comercializadorGrupo?.CUIL ?? 0;
                    data.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                }
                break;
        }

        return data;
    }
}
