using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTOrganizadoresComercializadores.Queries.GetById;

public class SRTComercializadorOrganizadorGetByIdHandler : IRequestHandler<SRTComercializadorOrganizadorGetByIdQuery, SRTComercializadorOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorOrganizadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorOrganizadorVm> Handle(SRTComercializadorOrganizadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializadorOrganizador");

        var data = mapper.Map<SRTComercializadorOrganizadorVm>(record);

        if (data.ReferenteDatosInterno > 0)
        {
            var referenteDato = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(data.ReferenteDatosInterno);
            if (referenteDato != null)
            {
                referenteDato.TrimAllStrings();
                data.RazonSocial = referenteDato.RazonSocial;
                data.DomicilioCalle = referenteDato.DomicilioCalle;
                data.DomicilioNro = referenteDato.DomicilioNro;
                data.DomicilioPiso = referenteDato.DomicilioPiso;
                data.DomicilioDpto = referenteDato.DomicilioDpto;
                data.DomicilioEntreCalle1 = referenteDato.DomicilioEntreCalle1;
                data.DomicilioEntreCalle2 = referenteDato.DomicilioEntreCalle2;
                data.CodLocalidadSrt = referenteDato.CodLocalidadSrt;
                data.CodLocalidadPostal = referenteDato.CodLocalidadPostal;
                data.FechaNacimiento = DateTimeHelper.FromClarionDate(referenteDato.FechaNacimiento);
            }
        }

        return data;
    }
}
