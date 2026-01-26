using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;
using static Dapper.SqlMapper;

namespace ArtApiGestionIntegral.logic.Features.SRTGruposOrganizadores.Commands.Update;

public class SRTComercializadorGOrganizadorUpdateHandler : IRequestHandler<SRTComercializadorGOrganizadorUpdateCommand, SRTComercializadorGOrganizadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorGOrganizadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorGOrganizadorVm> Handle(SRTComercializadorGOrganizadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(request.Interno);
        if (entity == null)
            throw new NotFoundException("No existe ComercializadorGrganizador");

        mapper.Map(request, entity);

        await unitOfWork.BeginTransactionAsync();

        var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == request.CUIL);
        if (referenteDatos == null)
        {
            referenteDatos = new();

            referenteDatos.CUIT = request.CUIL;
            referenteDatos.RazonSocial = request.RazonSocial;
            referenteDatos.FechaNacimiento = DateTimeHelper.ToClarionDate(request.FechaNacimiento ?? DateTime.MinValue.Date);
            referenteDatos.DomicilioCalle = request.DomocilioCalle;
            referenteDatos.DomicilioNro = request.DomicilioNumero;
            referenteDatos.DomicilioPiso = request.DomicilioPiso;
            referenteDatos.DomicilioEntreCalle1 = request.DomicilioEntreCalle;
            referenteDatos.DomicilioEntreCalle2 = request.DomicilioYCalle;
            referenteDatos.CodLocalidadSrt = request.CodLocalidad;
            referenteDatos.CodLocalidadPostal = request.CodPostal;
            referenteDatos.Email = request.Email;
            referenteDatos.Telefonos = request.Telefono;

            await unitOfWork.Repository<ReferenteDato>().AddAsync(referenteDatos);

            entity.ReferenteDatosInterno = referenteDatos.Interno;
        }
        else
        {
            referenteDatos.RazonSocial = request.RazonSocial;
            referenteDatos.FechaNacimiento = DateTimeHelper.ToClarionDate(request.FechaNacimiento ?? DateTime.MinValue.Date);
            referenteDatos.DomicilioCalle = request.DomocilioCalle;
            referenteDatos.DomicilioNro = request.DomicilioNumero;
            referenteDatos.DomicilioPiso = request.DomicilioPiso;
            referenteDatos.DomicilioEntreCalle1 = request.DomicilioEntreCalle;
            referenteDatos.DomicilioEntreCalle2 = request.DomicilioYCalle;
            referenteDatos.CodLocalidadSrt = request.CodLocalidad;
            referenteDatos.CodLocalidadPostal = request.CodPostal;
            referenteDatos.Email = request.Email;
            referenteDatos.Telefonos = request.Telefono;

            unitOfWork.Repository<ReferenteDato>().UpdateAsync(referenteDatos);

            entity.ReferenteDatosInterno = referenteDatos.Interno;
        }

        unitOfWork.Repository<SRTComercializadorGOrganizador>().UpdateAsync(entity);
        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorGOrganizadorVm>(entity);
    }
}
