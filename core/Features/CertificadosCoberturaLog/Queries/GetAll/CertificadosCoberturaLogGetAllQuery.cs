using core.Contracts;
using core.Vms;
using MediatR;

namespace core.Features.CertificadosCoberturaLog.Queries.GetAll;

public class CertificadosCoberturaLogGetAllQuery : IRequest<Pagination<CertificadoCoberturaLogVm>>, IPagination
{
    public long? Cuit { get; set; }
    public string? OrderBy { get; set; }
    public int PageIndex { get; set; } = IPagination.DefaultPageIndex;
    public int PageSize { get; set; } = IPagination.DefaultPageSize;
}
