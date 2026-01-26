using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Queries.GetAll;

public class SRTComercializadoresGOrganizadoresGetAllHandler : IRequestHandler<SRTComercializadoresGOrganizadoresGetAllQuery, List<SRTComercializadorGOrganizadorVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadoresGOrganizadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<List<SRTComercializadorGOrganizadorVm>> Handle(SRTComercializadoresGOrganizadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetAllAsync(new SRTComercializadoresGOrganizadoresSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTGruposOrganizadores");

        var data = mapper.Map<List<SRTComercializadorGOrganizadorVm>>(list);
        foreach (var item in data)
        {
            if (item.ReferenteDatosInterno > 0)
            {
                var referenteDato = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(item.ReferenteDatosInterno);
                if (referenteDato != null)
                {
                    referenteDato.TrimAllStrings();
                    item.RazonSocial = referenteDato.RazonSocial;
                    item.DomicilioCalle = referenteDato.DomicilioCalle;
                    item.DomicilioNro = referenteDato.DomicilioNro;
                    item.DomicilioPiso = referenteDato.DomicilioPiso;
                    item.DomicilioDpto = referenteDato.DomicilioDpto;
                    item.DomicilioEntreCalle1 = referenteDato.DomicilioEntreCalle1;
                    item.DomicilioEntreCalle2 = referenteDato.DomicilioEntreCalle2;
                    item.CodLocalidadSrt = referenteDato.CodLocalidadSrt;
                    item.CodLocalidadPostal = referenteDato.CodLocalidadPostal;
                    item.FechaNacimiento = DateTimeHelper.FromClarionDate(referenteDato.FechaNacimiento);
                }
            }
            item.TrimAllStrings();
        }

        return data;
    }
}
