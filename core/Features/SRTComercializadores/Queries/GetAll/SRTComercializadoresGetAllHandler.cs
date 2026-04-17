using core.Contracts;
using core.Exceptions;
using core.Helpers;
using core.Models;
using core.Features.SRTComercializadores.Specs;
using AutoMapper;
using MediatR;

namespace core.Features.SRTComercializadores.Queries.GetAll;

public class SRTComercializadoresGetAllHandler : IRequestHandler<SRTComercializadoresGetAllQuery, IReadOnlyList<VComercializador>>
{
    private readonly IUnitOfWork unitOfWork;
    private readonly IMapper mapper;

    public SRTComercializadoresGetAllHandler(IUnitOfWork unitOfWork, IMapper mapper)
    {
        this.unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<IReadOnlyList<VComercializador>> Handle(SRTComercializadoresGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await unitOfWork.Repository<VComercializador>().GetAllAsync(new SRTComercializadoresSpec(request));
        if (list == null || !list.Any())
            throw new NotFoundException("No se encontraron SRTComercializadores");

        foreach (var item in list)
        {
            item.TrimAllStrings();            
        }

        return list;
    }
}
