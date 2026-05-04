using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Models;
using core.Vms;
using MediatR;

namespace core.Features.Trabajadores.Queries.GetById;

public class TrabajadorGetByIdHandler
    : IRequestHandler<TrabajadorGetByIdQuery, TrabajadorVm?>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public TrabajadorGetByIdHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<TrabajadorVm?> Handle(
        TrabajadorGetByIdQuery request, CancellationToken cancellationToken)
    {
        var entity = await _unitOfWork.Repository<SvccTrabajador>()
            .GetFirstOrDefaultAsync(x => x.Interno == request.Id);

        if (entity == null)
            return null;

        // Validate presentation is pending
        if (entity.PresentacionInterno.HasValue)
        {
            var presentacion = await _unitOfWork.Repository<SvccPresentacion>()
                .GetFirstOrDefaultAsync(x => x.Interno == entity.PresentacionInterno);

            if (presentacion?.PresentacionFecha != null)
                throw new BadRequestException("La presentación no está en estado pendiente");
        }

        return _mapper.Map<SvccTrabajador, TrabajadorVm>(entity);
    }
}
