using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Specs;
using AutoMapper;
using MediatR;

namespace ArtApiGestionIntegral.logic.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllHandler : IRequestHandler<EmpleadorPagosComercializadorGetAllQuery, Pagination<VEmpleadorPagosComercializador>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public EmpleadorPagosComercializadorGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<VEmpleadorPagosComercializador>> Handle(EmpleadorPagosComercializadorGetAllQuery request, CancellationToken cancellationToken)
    {
        var comercializadoresInternos = new List<int>();
        request.ComercializadoresInternos?.Split(',').ToList().ForEach(x =>
        {
            if (int.TryParse(x, out int val))
            {
                comercializadoresInternos.Add(val);
            }
        });

        var totalRecords = await unitOfWork.Repository<VEmpleadorPagosComercializador>().CountAsync(x =>
            comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno.Value));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<VEmpleadorPagosComercializador>().GetAllAsync(new EmpleadorPagosComercializadorSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron VEmpleadorPagosComercializador");

        return new Pagination<VEmpleadorPagosComercializador>()
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = list
        };
    }
}
