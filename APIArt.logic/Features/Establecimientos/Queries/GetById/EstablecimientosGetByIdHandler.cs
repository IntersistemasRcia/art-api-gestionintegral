using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Establecimientos.Queries.GetById;

public class EstablecimientosGetByIdHandler : IRequestHandler<EstablecimientosGetByIdQuery, EstablecimientoVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientosGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EstablecimientoVm> Handle(EstablecimientosGetByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(request.Id);
        if (entity == null)
            throw new NotFoundException("No se encontró el Establecimiento");

        var SRTLocalidad = await _unitOfWork.Repository<SRTLocalidad>().GetFirstOrDefaultAsync(entity.SRTLocalidadInterno.Value);
        if (entity.SRTLocalidad == null)
            SRTLocalidad = new();

        entity.SRTLocalidad = SRTLocalidad;
        //if (entity.Ciiu.HasValue)
        //{
        //    var ciiuEntity = await _unitOfWork.Repository<RefCiiu>().GetFirstOrDefaultAsync(entity.Ciiu.Value);
        //    entity.CiiuDescripcion = ciiuEntity?.Descripcion;
        //}

        return _mapper.Map<EstablecimientoVm>(entity);
    }
}
