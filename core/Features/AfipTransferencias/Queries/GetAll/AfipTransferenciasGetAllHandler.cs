using ArtApiGestionIntegral.core.Vms;
using AutoMapper;
using core.Contracts;
using core.Exceptions;
using core.Features.AfipTransferencias.Specs;
using core.Helpers;
using core.Models;
using core.Vms;
using MediatR;
using System.Globalization;

namespace core.Features.AfipTransferencias.Queries.GetAll;

public class AfipTransferenciasGetAllHandler : IRequestHandler<AfipTransferenciasGetAllQuery, Pagination<AfipTransferenciaVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public AfipTransferenciasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<AfipTransferenciaVm>> Handle(AfipTransferenciasGetAllQuery request, CancellationToken cancellationToken)
    {
        if (request.Periodo.HasValue)
        {
            string input = request.FechaProceso.ToString();

            if (DateTime.TryParseExact(input, "yyyyMM", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaReferencia))
            {
                request.PrimerDia = new DateTime(fechaReferencia.Year, fechaReferencia.Month, 1);
                int diasDelMes = DateTime.DaysInMonth(fechaReferencia.Year, fechaReferencia.Month);
                request.UltimoDia = new DateTime(fechaReferencia.Year, fechaReferencia.Month, diasDelMes);
            }
            else
            {
                throw new Exception("Formato de fecha inválido.");
            }
        }        

        var totalRecords = await unitOfWork.Repository<AfipTransferencia>().CountAsync(x =>
        (!request.Periodo.HasValue || x.Periodo == request.Periodo) &&
        (!request.CuitContribuyente.HasValue || x.CuitContribuyente == request.CuitContribuyente) &&
        (!request.FechaProceso.HasValue || x.FechProc >= DateTimeHelper.ConvertirFecha(request.PrimerDia.Value) && x.FechProc <= DateTimeHelper.ConvertirFecha(request.UltimoDia.Value)));

        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);
        var list = await unitOfWork.Repository<AfipTransferencia>().GetAllAsync(new AfipTransferenciasSpec(request));

        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron AfipTransferencias");

        var data = mapper.Map<List<AfipTransferenciaVm>>(list);

        return new Pagination<AfipTransferenciaVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
