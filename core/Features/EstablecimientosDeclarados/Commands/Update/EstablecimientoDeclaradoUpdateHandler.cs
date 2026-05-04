using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Models.Common;
using core.Vms;
using MediatR;

namespace core.Features.EstablecimientosDeclarados.Commands.Update;

public class EstablecimientoDeclaradoUpdateHandler
    : IRequestHandler<EstablecimientoDeclaradoUpdateCommand, EstablecimientoDeclaradoVm>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public EstablecimientoDeclaradoUpdateHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<EstablecimientoDeclaradoVm> Handle(
        EstablecimientoDeclaradoUpdateCommand request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccEstablecimientoDeclarado>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id)
            ?? throw new NotFoundException($"No existe el Establecimiento Declarado {request.Id}");

        var presentacionId = entity.PresentacionInterno ?? 0;
        var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == presentacionId);

        if (presentacion == null || presentacion.PresentacionFecha != null)
            throw new BadRequestException("No existe presentación pendiente");

        // Update base entity
        entity.IdEstablecimientoDeclarado = request.IdEstablecimientoDeclarado;
        entity.IdEstablecimientoEmpresa = request.IdEstablecimientoEmpresa;
        entity.DescripcionActividad = request.DescripcionActividad;
        entity.CantTrabEventualesProd = request.CantTrabEventualesProd;
        entity.CantTrabEventualesAdmin = request.CantTrabEventualesAdmin;
        entity.CantTrabPropiosProd = request.CantTrabPropiosProd;
        entity.CantTrabPropiosAdmin = request.CantTrabPropiosAdmin;
        entity.Mail = request.Mail;
        entity.Telefono = request.Telefono;
        entity.CuilContacto = request.CuilContacto;
        entity.PermitidoFumar = request.PermitidoFumar;
        entity.LugaresCerradosParaFumar = request.LugaresCerradosParaFumar;
        entity.EmpleadorCuit = presentacion.EmpleadorCuit;
        entity.PresentacionInterno = presentacion.Interno;

        // Handle Puestos changes
        await UpdatePuestos(entity.Interno, request.Puestos?.ToList() ?? new List<PuestoVm>());

        // Handle Sectores changes
        await UpdateSectores(entity.Interno, request.Sectores?.ToList() ?? new List<SectorVm>());

        // Handle Responsables changes
        await UpdateResponsables(entity.Interno, request.Responsables?.ToList() ?? new List<ResponsableVm>());

        // Handle Contratistas changes
        await UpdateContratistas(entity.Interno, request.Contratistas?.ToList() ?? new List<ContratistaVm>());

        await _unitOfWork.Repository<SvccEstablecimientoDeclarado>().UpdateAsync(entity, true);

        return _mapper.Map<EstablecimientoDeclaradoVm>(entity);
    }

    private async Task UpdatePuestos(int establecimientoDeclaradoInterno, List<PuestoVm> requestPuestos)
    {
        var existing = await _unitOfWork.Repository<SvccPuesto>()
            .GetAllAsync(p => p.EstablecimientoDeclaradoInterno == establecimientoDeclaradoInterno);

        var existingIds = existing.Where(p => p.Interno > 0).Select(p => p.Interno).ToHashSet();
        var requestIds = requestPuestos.Where(p => p.Interno > 0).Select(p => p.Interno).ToHashSet();

        // Delete removed
        foreach (var p in existing.Where(p => !requestIds.Contains(p.Interno)))
            _unitOfWork.Repository<SvccPuesto>().Delete(p);

        // Add new
        foreach (var vm in requestPuestos.Where(p => p.Interno == 0))
        {
            var puesto = new SvccPuesto
            {
                EstablecimientoDeclaradoInterno = establecimientoDeclaradoInterno,
                IdPuesto = vm.IdPuesto,
                FechaInsert = vm.FechaInsert,
                Nombre = vm.Nombre,
                Ciuo = vm.Ciuo,
            };
            await _unitOfWork.Repository<SvccPuesto>().AddAsync(puesto, true);
        }
    }

    private async Task UpdateSectores(int establecimientoDeclaradoInterno, List<SectorVm> requestSectores)
    {
        var existing = await _unitOfWork.Repository<SvccSector>()
            .GetAllAsync(s => s.EstablecimientoDeclaradoInterno == establecimientoDeclaradoInterno);

        var requestIds = requestSectores.Where(s => s.Interno > 0).Select(s => s.Interno).ToHashSet();

        // Delete removed
        foreach (var s in existing.Where(s => !requestIds.Contains(s.Interno)))
            _unitOfWork.Repository<SvccSector>().Delete(s);

        // Add new
        foreach (var vm in requestSectores.Where(s => s.Interno == 0))
        {
            var sector = new SvccSector
            {
                EstablecimientoDeclaradoInterno = establecimientoDeclaradoInterno,
                IdSector = vm.IdSector,
                FechaInsert = vm.FechaInsert,
                Nombre = vm.Nombre,
                Ciiu = vm.Ciiu,
            };
            await _unitOfWork.Repository<SvccSector>().AddAsync(sector, true);
        }
    }

    private async Task UpdateResponsables(int establecimientoDeclaradoInterno, List<ResponsableVm> requestResponsables)
    {
        var existing = await _unitOfWork.Repository<SvccResponsable>()
            .GetAllAsync(r => r.EstablecimientoDeclaradoInterno == establecimientoDeclaradoInterno);

        var requestIds = requestResponsables.Where(r => r.Interno > 0).Select(r => r.Interno).ToHashSet();

        // Delete removed
        foreach (var r in existing.Where(r => !requestIds.Contains(r.Interno)))
            _unitOfWork.Repository<SvccResponsable>().Delete(r);

        // Add new
        foreach (var vm in requestResponsables.Where(r => r.Interno == 0))
        {
            var responsable = new SvccResponsable
            {
                EstablecimientoDeclaradoInterno = establecimientoDeclaradoInterno,
                IdResponsable = vm.IdResponsable,
                FechaInsert = vm.FechaInsert,
                CuilCuit = vm.CuilCuit,
                IdContratacion = vm.IdContratacion,
                IdRepresentacion = vm.IdRepresentacion,
                IdTipoProfesionalResponsable = vm.IdTipoProfesionalResponsable,
                Matricula = vm.Matricula,
                CantHorasAsignadas = vm.CantHorasAsignadas,
            };
            await _unitOfWork.Repository<SvccResponsable>().AddAsync(responsable, true);
        }
    }

    private async Task UpdateContratistas(int establecimientoDeclaradoInterno, List<ContratistaVm> requestContratistas)
    {
        var existing = await _unitOfWork.Repository<SvccContratistum>()
            .GetAllAsync(c => c.EstablecimientoDeclaradoInterno == establecimientoDeclaradoInterno);

        var requestIds = requestContratistas.Where(c => c.Interno > 0).Select(c => c.Interno).ToHashSet();

        // Delete removed
        foreach (var c in existing.Where(c => !requestIds.Contains(c.Interno)))
            _unitOfWork.Repository<SvccContratistum>().Delete(c);

        // Add new
        foreach (var vm in requestContratistas.Where(c => c.Interno == 0))
        {
            var contratista = new SvccContratistum
            {
                EstablecimientoDeclaradoInterno = establecimientoDeclaradoInterno,
                IdContratista = vm.IdContratista,
                FechaInsert = vm.FechaInsert,
                Cuit = vm.CUIT,
                Ciiu = vm.CIIU,
                CantidadTrabajadores = vm.CantidadTrabajadores,
            };
            await _unitOfWork.Repository<SvccContratistum>().AddAsync(contratista, true);
        }
    }
}
