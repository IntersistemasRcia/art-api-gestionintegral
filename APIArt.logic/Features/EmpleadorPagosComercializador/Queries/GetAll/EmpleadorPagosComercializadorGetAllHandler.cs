using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllHandler : IRequestHandler<EmpleadorPagosComercializadorGetAllQuery, IReadOnlyList<VEmpleadorPagosComercializador>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public EmpleadorPagosComercializadorGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<VEmpleadorPagosComercializador>> Handle(EmpleadorPagosComercializadorGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<VEmpleadorPagosComercializador>().GetAllAsync(new EmpleadorPagosComercializadorSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron VEmpleadorPagosComercializador");
            
        return list;        
    }
}
