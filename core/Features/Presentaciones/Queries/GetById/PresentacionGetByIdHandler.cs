using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Presentaciones.Queries.GetById;

public class PresentacionGetByIdHandler
    : IRequestHandler<PresentacionGetByIdQuery, PresentacionVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public PresentacionGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<PresentacionVm?> Handle(
        PresentacionGetByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccPresentacion>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (entity == null)
            throw new NotFoundException("No se encontró la presentación con el ID proporcionado.");

        var ret = _mapper.Map<SvccPresentacion, PresentacionVm>(entity);

        var referenteDatos = await _unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == ret.EmpleadorCuit);
        if (referenteDatos != null)
        {
            ret.EmpleadorRazonSocial = referenteDatos.RazonSocial;
        }

        return ret;
    }
}
