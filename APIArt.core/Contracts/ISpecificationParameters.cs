using APIArt.core.Models.Common;
using System.Linq.Expressions;

namespace APIArt.core.Contracts;

public interface ISpecificationParameters<T> where T : BaseModel
{
    string Page { get; set; }

    string Sort { get; set; }

    int GetPageIndex();

    int GetPageSize();

    ISpecification<T>.PaginationDetails GetPagination();

    ISet<ISpecification<T>.OrderDetails> GetOrder();

    Expression<Func<T, bool>> GetCriteria() { return null; }

    ISpecification<T>.OrderDetails StringToOrderDetails(string str) { return new(); }

}
