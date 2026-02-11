using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models;
using APIArt.core.Specification;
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
        var spec = new BaseSpecification<RefEstablecimiento>(r => r.Interno == request.Id);
        if (request.Activos is bool activos)
        {
            spec.Criteria = activos
                ? spec.Criteria.And(r => r.BajaMotivo == null || r.BajaMotivo == 0)
                : spec.Criteria.And(r => r.BajaMotivo != null && r.BajaMotivo != 0);
        }

        var entity = await _unitOfWork.Repository<RefEstablecimiento>().GetFirstOrDefaultAsync(spec);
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
