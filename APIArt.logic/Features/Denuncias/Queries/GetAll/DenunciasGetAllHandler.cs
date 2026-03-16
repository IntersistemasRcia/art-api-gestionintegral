using APIArt.core.Contracts;
using APIArt.core.Exceptions;
using APIArt.core.Helpers;
using APIArt.core.Models.Denuncias;
using APIArt.core.Vms;
using APIArt.logic.Features.Denuncias.Specs;
using AutoMapper;
using MediatR;

namespace APIArt.logic.Features.Denuncias.Queries.GetAll;

public class DenunciasGetAllHandler : IRequestHandler<DenunciasGetAllQuery, Pagination<DenunciaGetAllVm>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public DenunciasGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Pagination<DenunciaGetAllVm>> Handle(DenunciasGetAllQuery request, CancellationToken cancellationToken)
    {
        // Implementación de paginación
        request.PageIndex = Math.Max(1, request.PageIndex);
        request.PageSize = Math.Max(1, request.PageSize);

        var totalRecords = await unitOfWork.Repository<Denuncia>().CountAsync(x => (!request.EmpCuit.HasValue || x.EmpCuit == request.EmpCuit) && (string.IsNullOrEmpty(request.Estado) || x.DenunciaSiniestros.Any(y => y.Estado.Trim() == request.Estado)), "DenunciaSiniestros");
        //var  = new List<Denuncia>(registros);

        //if (!string.IsNullOrEmpty(request.Estado))
        //{
        //    foreach (var item in registros)
        //    {
        //        item.DenunciaSiniestros = [];
        //        item.DenunciaSiniestros.AddRange(await unitOfWork.Repository<DenunciaSiniestro>().GetAllAsync(x => x.Denuncia == item.DenunciaNro && x.Estado.Trim() == request.Estado));
        //        if (item.DenunciaSiniestros.Count == 0 || item.DenunciaSiniestros.OrderByDescending(y => y.UpdatedAt).FirstOrDefault().Estado.Trim() != request.Estado)
        //        {
        //            totalRecords.Remove(item);
        //        }
        //    }
        //}
        if (totalRecords == 0) 
        {
            throw new NotFoundException("No se encontraron Denuncias");
        }

        

        var list = await unitOfWork.Repository<Denuncia>().GetAllAsync(new DenunciasSpec(request));
        if (list.Count == 0) 
        {
            throw new NotFoundException("No se encontraron Denuncias");
        }

        foreach (var item in list)
        {
            item.TrimAllStrings();
        }
        var data = mapper.Map<List<DenunciaGetAllVm>>(list);

        return new Pagination<DenunciaGetAllVm>
        {
            Count = totalRecords,
            Index = request.PageIndex,
            Size = request.PageSize > totalRecords ? totalRecords : request.PageSize,
            Data = data
        };
    }
}
