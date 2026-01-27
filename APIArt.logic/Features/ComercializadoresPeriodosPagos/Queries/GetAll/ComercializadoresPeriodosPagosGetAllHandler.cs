using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using ArtApiGestionIntegral.core.Models.SRT;
using ArtApiGestionIntegral.core.Vms;
using ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Specs;
using ArtApiGestionIntegral.logic.Features.SRTPolizas.Specs;
using AutoMapper;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ArtApiGestionIntegral.logic.Features.ComercializadoresPeriodosPagos.Queries.GetAll;

public class ComercializadoresPeriodosPagosGetAllHandler : IRequestHandler<ComercializadoresPeriodosPagosGetAllQuery, Pagination<VComercializadorPeriodosPago>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public ComercializadoresPeriodosPagosGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<VComercializadorPeriodosPago>> Handle(ComercializadoresPeriodosPagosGetAllQuery request, CancellationToken cancellationToken)
    {
        var comercializadoresInternos = new List<int>();
        request.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        var totalRecords = await unitOfWork.Repository<VComercializadorPeriodosPago>().CountAsync(x => 
            comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<VComercializadorPeriodosPago>().GetAllAsync(new ComercializadoresPeriodosPagosSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron VComercializadorPeriodosPago");
            
        return new Pagination<VComercializadorPeriodosPago>()
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = list
        };        
    }
}
