using APIArt.core.Exceptions;
using APIArt.core.Models;
using APIArt.core.Vms;
using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Features.Paises.Queries.GetAll;

public class PaisesGetAllHandler : IRequestHandler<PaisesGetAllQuery, List<PaisVm>>
{
    private APIArtDbContext context;
    private IMapper mapper;

    public PaisesGetAllHandler(APIArtDbContext context, IMapper mapper)
    {
        this.context = context;
        this.mapper = mapper;
    }

    public async Task<List<PaisVm>> Handle(PaisesGetAllQuery request, CancellationToken cancellationToken)
    {
        var list = await context.Set<RefPais>().ToListAsync(cancellationToken);
        if (list == null || list.Count == 0)
        {
            throw new NotFoundException("No se encontraron Paises");
        }

        return mapper.Map<List<PaisVm>>(list.OrderBy(x => x.Pais));
    }
}
