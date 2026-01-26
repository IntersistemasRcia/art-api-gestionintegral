using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Models.FormulariosRAR;
using APIArt.core.Vms;
using APIArt.logic.Features.FormulariosRAR.Queries.GetById;
using APIArt.logic.Features.FormulariosRAR.Specs;
using APIArt.logic.Helpers;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using MediatR;
using static Dapper.SqlMapper;

namespace ArtApiGestionIntegral.logic.Features.SRTComercializadores.Commands.Update;

public class SRTComercializadorUpdateHandler : IRequestHandler<SRTComercializadorUpdateCommand, SRTComercializadorVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadorUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<SRTComercializadorVm> Handle(SRTComercializadorUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await unitOfWork.Repository<SRTComercializador>().GetFirstOrDefaultAsync(request.Interno);
        if (entity == null)
            throw new NotFoundException("No existe Comercializador");

        mapper.Map(request, entity);

        await unitOfWork.BeginTransactionAsync();        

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

        unitOfWork.Repository<SRTComercializador>().UpdateAsync(entity);

        await unitOfWork.CommitAsync();

        return mapper.Map<SRTComercializadorVm>(entity);
    }
}
