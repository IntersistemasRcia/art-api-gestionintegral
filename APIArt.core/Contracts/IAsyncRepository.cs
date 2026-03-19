using APIArt.core.Models.Common;
using Microsoft.AspNetCore.JsonPatch;
using System.Linq.Expressions;

namespace APIArt.core.Contracts;

public interface IAsyncRepository<T> where T : BaseModel
{
    Task<IReadOnlyList<T>> GetAllAsync();

    Task<IReadOnlyList<T>> GetAllAsync(ISpecification<T> spec, bool disableTracking = true);

    Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>> expression);

    Task<T?> GetFirstOrDefaultAsync(ISpecification<T> spec);

    Task<T> GetFirstOrDefaultAsync(int id);

    Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> expression);

    Task<T?> GetLastInternoAsync(Expression<Func<T, bool>> filter);

    Task<T> AddAsync(T Entity, bool? saveChanges = false);

    Task<T> UpdateAsync(T Entity, bool? saveChanges = false);

    void Delete(T Entity);

    Task<int> CountAsync(Expression<Func<T, bool>> criteria);

    Task<int> CountAsync(Expression<Func<T, bool>> criteria, string include);

    void Patch(T Entity, JsonPatchDocument model);
}
