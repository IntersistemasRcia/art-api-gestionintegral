using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Commands.Create;

public class EstablecimientoDeclaradoCreateHandler
    : IRequestHandler<EstablecimientoDeclaradoCreateCommand, EstablecimientoDeclaradoVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientoDeclaradoCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EstablecimientoDeclaradoVm> Handle(
        EstablecimientoDeclaradoCreateCommand request, CancellationToken cancellationToken)
    {
        var presentacion = await ResolvePresentacionPendienteAsync(request);

        var entity = new SvccEstablecimientoDeclarado
        {
            EmpleadorCuit = presentacion.EmpleadorCuit,
            IdEstablecimientoDeclarado = request.IdEstablecimientoDeclarado,
            IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa,
            DescripcionActividad = request.DescripcionActividad,
            CantTrabEventualesProd = request.CantTrabEventualesProd,
            CantTrabEventualesAdmin = request.CantTrabEventualesAdmin,
            CantTrabPropiosProd = request.CantTrabPropiosProd,
            CantTrabPropiosAdmin = request.CantTrabPropiosAdmin,
            Mail = request.Mail,
            Telefono = request.Telefono,
            CuilContacto = request.CuilContacto,
            PermitidoFumar = request.PermitidoFumar,
            LugaresCerradosParaFumar = request.LugaresCerradosParaFumar,
            PresentacionInterno = presentacion.Interno,
        };

        // Create child entities after parent is persisted to get the ID
        if (request.Puestos is not null && request.Puestos.Count > 0)
        {
            foreach (var p in request.Puestos)
            {
                var puesto = new SvccPuesto
                {
                    EstablecimientoDeclaradoInterno = entity.Interno,
                    IdPuesto = p.IdPuesto,
                    FechaInsert = p.FechaInsert,
                    Nombre = p.Nombre,
                    Ciuo = p.Ciuo,
                };
                await _unitOfWork.Repository<SvccPuesto>().AddAsync(puesto, true);
            }
        }

        if (request.Sectores is not null && request.Sectores.Count > 0)
        {
            foreach (var s in request.Sectores)
            {
                var sector = new SvccSector
                {
                    EstablecimientoDeclaradoInterno = entity.Interno,
                    IdSector = s.IdSector,
                    FechaInsert = s.FechaInsert,
                    Nombre = s.Nombre,
                    Ciiu = s.Ciiu,
                };
                await _unitOfWork.Repository<SvccSector>().AddAsync(sector, true);
            }
        }

        if (request.Responsables is not null && request.Responsables.Count > 0)
        {
            foreach (var r in request.Responsables)
            {
                var responsable = new SvccResponsable
                {
                    EstablecimientoDeclaradoInterno = entity.Interno,
                    IdResponsable = r.IdResponsable,
                    FechaInsert = r.FechaInsert,
                    CuilCuit = r.CuilCuit,
                    IdContratacion = r.IdContratacion,
                    IdRepresentacion = r.IdRepresentacion,
                    IdTipoProfesionalResponsable = r.IdTipoProfesionalResponsable,
                    Matricula = r.Matricula,
                    CantHorasAsignadas = r.CantHorasAsignadas,
                };
                await _unitOfWork.Repository<SvccResponsable>().AddAsync(responsable, true);
            }
        }

        if (request.Contratistas is not null && request.Contratistas.Count > 0)
        {
            foreach (var c in request.Contratistas)
            {
                var contratista = new SvccContratistum
                {
                    EstablecimientoDeclaradoInterno = entity.Interno,
                    IdContratista = c.IdContratista,
                    FechaInsert = c.FechaInsert,
                    Cuit = c.CUIT,
                    Ciiu = c.CIIU,
                    CantidadTrabajadores = c.CantidadTrabajadores,
                };
                await _unitOfWork.Repository<SvccContratistum>().AddAsync(contratista, true);
            }
        }

        await _unitOfWork.Repository<SvccEstablecimientoDeclarado>().AddAsync(entity, true);

        return _mapper.Map<EstablecimientoDeclaradoVm>(entity);
    }

    private async Task<SvccPresentacion> ResolvePresentacionPendienteAsync(EstablecimientoDeclaradoCreateCommand request)
    {
        SvccPresentacion? presentacion = null;

        if (request.PresentacionId.HasValue)
        {
            presentacion = await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == request.PresentacionId.Value);
        }
        else if (request.Cuit > 0)
        {
            var spec = new BaseSpecification<SvccPresentacion>(x => x.EmpleadorCuit == request.Cuit)
            {
                Order = new HashSet<ISpecification<SvccPresentacion>.OrderDetails>
                {
                    new() { By = x => x.Interno, Descending = true }
                },
                Pagination = new() { Skip = 0, Take = 1 }
            };

            var list = await _unitOfWork.Repository<SvccPresentacion>().GetAllAsync(spec);
            presentacion = list.FirstOrDefault();
        }

        if (presentacion == null || presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        return presentacion;
    }
}
