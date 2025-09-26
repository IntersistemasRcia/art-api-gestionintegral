using APIArt.core.Contracts;
using APIArt.core.Models.Common;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace APIArt.core.Specification;

public class BaseSpecification<T> : ISpecification<T> where T : BaseModel
{
    public BaseSpecification() { }

    public BaseSpecification(Expression<Func<T, bool>> criteria)
    {
        Criteria = criteria;
    }

    public BaseSpecification(BaseSpecificationParameters<T> parameters)
    {
        Pagination = parameters.GetPagination();
        Order = parameters.GetOrder();
        Criteria = parameters.GetCriteria();
    }

    public Expression<Func<T, bool>> Criteria { get; set; }

    public List<Func<IQueryable<T>, IIncludableQueryable<T, object>>> Includes { get; } = new List<Func<IQueryable<T>, IIncludableQueryable<T, object>>>();

    public List<string> IncludeStrings { get; } = new List<string>();

    public ISet<ISpecification<T>.OrderDetails> Order { get; set; }

    public ISpecification<T>.PaginationDetails Pagination { get; set; }

    protected void AddInclude(Func<IQueryable<T>, IIncludableQueryable<T, object>> includeExpression)
    {
        Includes.Add(includeExpression);
    }

    protected void AddInclude(string includeString)
    {
        IncludeStrings.Add(includeString);
    }
}
