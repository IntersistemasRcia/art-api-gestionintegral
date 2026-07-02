using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Models.FormulariosRAR;
using core.Vms;
using core.Features.FormulariosRAR.Queries.GetById;
using core.Features.FormulariosRAR.Specs.v0;
using AutoMapper;
using MediatR;

namespace core.Features.FormRAR.Queries.GetById;

public class FormRARGetByIdHandler : IRequestHandler<FormRARGetByIdQuery, FormularioRARVm>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public FormRARGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<FormularioRARVm> Handle(FormRARGetByIdQuery request, CancellationToken cancellationToken)
    {
        var record = await unitOfWork.Repository<FormularioRAR>().GetFirstOrDefaultAsync(new FormRARSpec(request));
        if (record == null)
            throw new NotFoundException("No se encontraro Formulario RAR");

        var ciius4 = await unitOfWork.Repository<RefCiiu4>().GetAllAsync();

        var refEstablecimiento = await unitOfWork.Repository<RefEstablecimiento>()
            .GetFirstOrDefaultAsync(record.InternoEstablecimiento);
        //if (refEstablecimiento != null)
        //{

        //    refEstablecimiento.ReferenteDatos = await unitOfWork.Repository<ReferenteDato>()
        //        .GetFirstOrDefaultAsync(x => x.CUIT == refEstablecimiento.CUIT);

        //    if (refEstablecimiento.ReferenteDatos != null)
        //    {
        //        refEstablecimiento.ReferenteDatos.RefEmpleador = await unitOfWork.Repository<RefEmpleador>()
        //        .GetFirstOrDefaultAsync(x => x.CUIT == refEstablecimiento.ReferenteDatos.CUIT);
        //    }
        //}

        var data = mapper.Map<FormularioRARVm>(record);

        data.EstablecimientoActividadPrincipal = ciius4.FirstOrDefault(x => x.Interno == refEstablecimiento?.Ciiu)?.Descripcion4 ?? string.Empty;
        data.EstablecimientoActividadSecundaria = ciius4.FirstOrDefault(x => x.Interno == refEstablecimiento?.Ciiu2)?.Descripcion2 ?? string.Empty;

        return data;
    }
}
