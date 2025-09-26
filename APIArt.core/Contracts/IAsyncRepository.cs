using APIArt.core.Models.Common;
using Microsoft.AspNetCore.JsonPatch;

namespace APIArt.core.Contracts;

public interface IAsyncRepository<T> where T : BaseModel
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<IReadOnlyList<T>> GetAllAsync(ISpecification<T> spec, bool disableTracking = true);
    Task<T?> GetFirstOrDefaultAsync(ISpecification<T> spec);
    Task<T> GetFirstOrDefaultAsync(int id);
    Task<T> AddAsync(T Entity);
    Task<T> UpdateAsync(T Entity);
    Task DeleteAsync(T Entity);
    Task<int> CountAsync(ISpecification<T> spec);
    void PatchAsync(T Entity, JsonPatchDocument model);
}
