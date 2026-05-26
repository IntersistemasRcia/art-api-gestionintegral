using AutoMapper;
using core.Contracts;
using core.Features.SRTAsociados;
using core.Helpers;
using core.Models;
using core.Models.SRT;
using MediatR;

namespace core.Features.SRTComercializadorAsociados.Queries.GetByComercializador;

public class SRTComercializadorAsociadosGetByComercializadorHandler : IRequestHandler<SRTComercializadorAsociadosGetByComercializadorQuery, IReadOnlyList<SRTComercializadorAsociadoResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;
    private readonly ICacheService cacheService;

    public SRTComercializadorAsociadosGetByComercializadorHandler(IUnitOfWork unitOfWork, IMapper mapper, ICacheService cacheService)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
        this.cacheService = cacheService;
    }

    public async Task<IReadOnlyList<SRTComercializadorAsociadoResponse>> Handle(SRTComercializadorAsociadosGetByComercializadorQuery request, CancellationToken cancellationToken)
    {
        var records = (await unitOfWork.Repository<SRTComercializadorAsociado>()
            .GetAllAsync(x => !request.SRTComercializadorInterno.HasValue || x.SRTComercializadorInterno == request.SRTComercializadorInterno));

        if (request.IncluirInactivos == false)
            records = records.RegistrosVigentesActivos();

        var result = mapper.Map<IReadOnlyList<SRTComercializadorAsociadoResponse>>(records);

        foreach (var item in result)
        {
            switch (item.Tipo)
            {
                case "Organizador":

                    var comercializadorOrganizador = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(item.AsociadoId);
                    if (comercializadorOrganizador != null)
                    {
                        var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorOrganizador.CUIL);

                        comercializadorOrganizador.TrimAllStrings();
                        item.Descripcion = comercializadorOrganizador.Observaciones;
                        item.Interno = comercializadorOrganizador.Interno;
                        item.CUIL = comercializadorOrganizador?.CUIL ?? 0;
                        item.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                    }

                    break;


                case "Grupo":
                    var comercializadorGrupo = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(item.AsociadoId);
                    if (comercializadorGrupo != null)
                    {
                        var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == comercializadorGrupo.CUIL);

                        comercializadorGrupo.TrimAllStrings();
                        item.Descripcion = comercializadorGrupo.Descripcion;
                        item.Interno = comercializadorGrupo.Interno;
                        item.CUIL = comercializadorGrupo?.CUIL ?? 0;
                        item.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
                    }
                    break;
            }
        }

        if (request.CUIL.HasValue)
        {
            result = result.Where(x => x.CUIL == request.CUIL.Value).ToList();
        }

        return result;
    }
}
