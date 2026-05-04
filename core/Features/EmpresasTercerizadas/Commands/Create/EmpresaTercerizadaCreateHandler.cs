using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Specification;
using core.Vms;
using MediatR;

namespace core.Features.EmpresasTercerizadas.Commands.Create;

public class EmpresaTercerizadaCreateHandler
    : IRequestHandler<EmpresaTercerizadaCreateCommand, EmpresaTercerizadaVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EmpresaTercerizadaCreateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EmpresaTercerizadaVm> Handle(
        EmpresaTercerizadaCreateCommand request, CancellationToken cancellationToken)
    {
        var presentacion = await ResolvePresentacionPendienteAsync(request);

        var entity = new SvccEmpresaTercerizadum
        {
            EmpleadorCuit = presentacion.EmpleadorCuit,
            IdEmpresaTercerizada = request.IdEmpresaTercerizada,
            IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa,
            Cuit = request.CUIT,
            Ciiu = request.CIIU,
            CantidadTrabajadores = request.CantidadTrabajadores,
            PresentacionInterno = presentacion.Interno,
            FechaInsert = DateOnly.FromDateTime(DateTime.Now),
        };

        await _unitOfWork.Repository<SvccEmpresaTercerizadum>().AddAsync(entity, true);

        return _mapper.Map<EmpresaTercerizadaVm>(entity);
    }

    private async Task<SvccPresentacion> ResolvePresentacionPendienteAsync(EmpresaTercerizadaCreateCommand request)
    {
        SvccPresentacion? presentacion = null;

        if (request.PresentacionId.HasValue)
        {
            var byId = request.PresentacionId.Value;
            presentacion = await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == byId);
        }
        else if (request.Cuit > 0)
        {
            var cuit = request.Cuit;
            var spec = new BaseSpecification<SvccPresentacion>(x => x.EmpleadorCuit == cuit)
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
