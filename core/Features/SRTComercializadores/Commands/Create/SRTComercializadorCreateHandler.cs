using core.Contracts;
using core.Models;
using core.Helpers;
using core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;
using core.Exceptions;

namespace core.Features.SRTComercializadores.Commands.Create;

public class SRTComercializadorCreateHandler : IRequestHandler<SRTComercializadorCreateCommand, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorCreateCommand request, CancellationToken cancellationToken)
    {
        foreach (var asociado in request.ComercializadorAsociados)
        {
            if (asociado.Tipo == "Grupo")
            {
                var grupo = await unitOfWork.Repository<SRTComercializadorGOrganizador>().GetFirstOrDefaultAsync(x => x.Interno == asociado.AsociadoId);
                if (grupo == null)
                    throw new BadRequestException($"No existe el SRTComercializadorGOrganizador con Interno {asociado.AsociadoId}.");
            }
            else if (asociado.Tipo == "Organizador")
            {
                var organizador = await unitOfWork.Repository<SRTComercializadorOrganizador>().GetFirstOrDefaultAsync(x => x.Interno == asociado.AsociadoId);
                if (organizador == null)
                    throw new BadRequestException($"No existe el SRTComercializadorOrganizador con Interno {asociado.AsociadoId}.");
            }            
        }

        var entity = mapper.Map<SRTComercializador>(request);

        var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == request.Cuil);
        if (referenteDatos == null)
        {
            referenteDatos = new();

            referenteDatos.CUIT = request.Cuil;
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

            await unitOfWork.Repository<ReferenteDato>().AddAsync(referenteDatos, true);            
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

            await unitOfWork.Repository<ReferenteDato>().UpdateAsync(referenteDatos, true);            
        }

        entity.ReferenteDatosInterno = referenteDatos.Interno;
       
        await unitOfWork.Repository<SRTComercializador>().AddAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorVm>(entity);
    }
}
