using APIArt.core.Contracts;
using APIArt.core.Models.Common;
using Microsoft.EntityFrameworkCore;

namespace APIArt.logic.Specification;

public class SpecificationEvaluator<T> where T : BaseModel
{
    public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
    {
        if (spec.Criteria != null)
        {
            inputQuery = inputQuery.Where(spec.Criteria);
        }

        if (spec.Order != null)
        {
            bool isOrdered = false;
            foreach (ISpecification<T>.OrderDetails order in spec.Order)
            {
                if (isOrdered)
                {
                    IOrderedQueryable<T> ordered = inputQuery as IOrderedQueryable<T>;
                    inputQuery = (order.Descending) ? ordered.ThenByDescending(order.By) : ordered.ThenBy(order.By);
                }
                else
                {
                    inputQuery = (order.Descending) ? inputQuery.OrderByDescending(order.By) : inputQuery.OrderBy(order.By);
                    isOrdered = true;
                }
            }
        }

        if (spec.Pagination != null)
        {
            inputQuery = inputQuery.Skip(spec.Pagination.Skip).Take(spec.Pagination.Take);
        }

        // Includes all expression-based includes
        inputQuery = spec.Includes.Aggregate(inputQuery,
                                (current, include) => include(current));

        // Include any string-based include statements
        inputQuery = spec.IncludeStrings.Aggregate(inputQuery,
                                (current, include) => current.Include(include));

        return inputQuery;
    }
}