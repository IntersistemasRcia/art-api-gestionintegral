using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Specs;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

public class ComercializadoresPeriodosPagosGetAllHandler : IRequestHandler<ComercializadoresPeriodosPagosGetAllQuery, IReadOnlyList<VComercializadorPeriodosPago>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ComercializadoresPeriodosPagosGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<VComercializadorPeriodosPago>> Handle(ComercializadoresPeriodosPagosGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<VComercializadorPeriodosPago>().GetAllAsync(new ComercializadoresPeriodosPagosSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron VComercializadorPeriodosPago");
            
            return list;        
    }
}
