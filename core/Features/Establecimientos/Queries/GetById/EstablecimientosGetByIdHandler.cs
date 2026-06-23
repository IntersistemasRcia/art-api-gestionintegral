using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Specification;
using core.Vms;
using AutoMapper;
using MediatR;
using Dapper;

namespace core.Features.Establecimientos.Queries.GetById;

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

        var SRTLocalidad = await _unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTLocalidad>("SELECT * FROM SRTLocalidad WHERE Interno = @Interno", new { Interno = entity.SRTLocalidadInterno.Value });

        if (SRTLocalidad != null && SRTLocalidad?.ProvinciaId > 0)
        {
            var SRTProvincia = await _unitOfWork.SqlConnection.QueryFirstOrDefaultAsync<SRTProvincia>("SELECT * FROM SRTProvincias WHERE Interno = @Interno", new { Interno = SRTLocalidad.ProvinciaId });
            SRTLocalidad.SRTProvincia = SRTProvincia;
        }

        if (entity.SRTLocalidad == null)
            entity.SRTLocalidad = new();
        
        entity.SRTLocalidad = SRTLocalidad;
        //if (entity.Ciiu.HasValue)
        //{
        //    var ciiuEntity = await _unitOfWork.Repository<RefCiiu>().GetFirstOrDefaultAsync(entity.Ciiu.Value);
        //    entity.CiiuDescripcion = ciiuEntity?.Descripcion;
        //}

        return _mapper.Map<EstablecimientoVm>(entity);
    }
}
