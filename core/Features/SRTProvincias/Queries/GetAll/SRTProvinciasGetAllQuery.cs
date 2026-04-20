using core.Vms;
using MediatR;

namespace core.Features.SRTProvincias.Queries.GetAll;

public class SRTProvinciasGetAllQuery : IRequest<List<SRTProvinciaVm>>
{
}
