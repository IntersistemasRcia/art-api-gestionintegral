using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Queries.GetById;

public class SRTComercializadorGetByIdHandler : IRequestHandler<SRTComercializadorGetByIdQuery, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializador");

        record.TrimAllStrings();
        var data = mapper.Map<SRTComercializadorVm>(record);

        if (data.ReferenteDatosInterno > 0)
        {
            var referenteDato = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(data.ReferenteDatosInterno.Value);
            if (referenteDato != null)
            {
                referenteDato.TrimAllStrings();                
                data.ReferenteRazonSocial = referenteDato.RazonSocial;
                data.ReferenteDomicilioCalle = referenteDato.DomicilioCalle;
                data.ReferenteDomicilioNro = referenteDato.DomicilioNro;
                data.ReferenteDomicilioPiso = referenteDato.DomicilioPiso;
                data.ReferenteDomicilioDpto = referenteDato.DomicilioDpto;
                data.ReferenteDomicilioEntreCalle1 = referenteDato.DomicilioEntreCalle1;
                data.ReferenteDomicilioEntreCalle2 = referenteDato.DomicilioEntreCalle2;
                data.ReferenteCodLocalidadSrt = referenteDato.CodLocalidadSrt;
                data.ReferenteCodLocalidadPostal = referenteDato.CodLocalidadPostal;
                data.ReferenteFechaNacimiento = DateTimeHelper.FromClarionDate(referenteDato.FechaNacimiento);
            }
        }

        return data;
    }
}
