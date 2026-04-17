using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Helpers;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;

namespace core.Features.SRTGruposOrganizadores.Queries.GetById;

public class SRTComercializadorGOrganizadorGetByIdHandler : IRequestHandler<SRTComercializadorGOrganizadorGetByIdQuery, SRTComercializadorGOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGOrganizadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorGOrganizadorVm> Handle(SRTComercializadorGOrganizadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(request.Id);
        if (record == null)
            throw new NotFoundException("No se encontró SRTComercializadorGOrganizador");

        var data = mapper.Map<SRTComercializadorGOrganizadorVm>(record);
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
