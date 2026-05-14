using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.EmpleadorPagosComercializador.Specs;
using core.Models;
using core.Vms;
using MediatR;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace core.Features.EmpleadorPagosComercializador.Queries.GetAll;

public class EmpleadorPagosComercializadorGetAllHandler : IRequestHandler<EmpleadorPagosComercializadorGetAllQuery, Pagination<EmpleadorPagoComercializadorResponse>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public EmpleadorPagosComercializadorGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<EmpleadorPagoComercializadorResponse>> Handle(EmpleadorPagosComercializadorGetAllQuery request, CancellationToken cancellationToken)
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
            comercializadoresInternos.Count == 0 || comercializadoresInternos.Contains(x.SrtcomercializadorInterno.Value) && (!request.Periodo.HasValue || x.Periodo == request.Periodo.Value));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var list = await unitOfWork.Repository<VEmpleadorPagosComercializador>().GetAllAsync(new EmpleadorPagosComercializadorSpec(request));
        var data = mapper.Map<List<EmpleadorPagoComercializadorResponse>>(list);
        foreach (var item in data)
        {
            var referenteDatos = await unitOfWork.Repository<ReferenteDato>().GetFirstOrDefaultAsync(x => x.CUIT == item.Cuit);
            item.RazonSocial = referenteDatos?.RazonSocial ?? string.Empty;
        }

        return new Pagination<EmpleadorPagoComercializadorResponse>()
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
