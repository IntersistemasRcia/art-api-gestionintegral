using core.Contracts;
using core.Models;
using core.Models.Common;
using core.Specification;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query;
using System.Linq.Expressions;

namespace core.Persistence;

public class AsyncRepository<T> : IAsyncRepository<T> where T : BaseModel
{
    public APIArtDbContext context;

    public AsyncRepository(APIArtDbContext context)
    {
        this.context = context;
    }

    public async Task<T> AddAsync(T Entity, bool? saveChanges = false)
    {
        await context.Set<T>().AddAsync(Entity);

        if (saveChanges.HasValue && saveChanges.Value)
            await context.SaveChangesAsync();

        return Entity;
    }

    public async Task<T> UpdateAsync(T Entity, bool? saveChanges = false)
    {
        context.Set<T>().Attach(Entity);
        context.Entry(Entity).State = EntityState.Modified;

        if (saveChanges.HasValue && saveChanges.Value)
            await context.SaveChangesAsync();

        return Entity;
    }

    public void Delete(T Entity)
    {
        //context.Set<T>().Remove(Entity);
        context.Entry(Entity).State = EntityState.Deleted;
        //await context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await context.Set<T>().AsNoTracking().ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(ISpecification<T> spec, bool disableTracking = true)
    {
        if (disableTracking)
            return await ApplySpecification(spec).AsNoTracking().ToListAsync();

        return await ApplySpecification(spec).ToListAsync();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync(Expression<Func<T, bool>> expression)
    {
        return await context.Set<T>().AsNoTracking().Where(expression).ToListAsync();
    }

    public virtual async Task<T> GetFirstOrDefaultAsync(int id)
    {
        var entity = await context.Set<T>().FindAsync(id);
        //if (entity == null)
        //{
        //    throw new NotFoundException(typeof(T).Name, id);
        //}

        return entity;
    }

    public virtual Task<T?> GetLastInternoAsync(Expression<Func<T, bool>> filter)
    {
        return context.Set<T>()
            .AsNoTracking()          
            .Where(filter)
            .OrderBy(e => e.Interno)
            .LastOrDefaultAsync();
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>> criteria)
    {
        return (await context.Set<T>().AsNoTracking().Where(criteria).ToListAsync()).Count;
    }

    public async Task<int> CountAsync(Expression<Func<T, bool>> criteria, string include)
    {
        return (await context.Set<T>().Include(include).AsNoTracking().Where(criteria).ToListAsync()).Count;
    }

    private IQueryable<T> ApplySpecification(ISpecification<T> spec)
    {
        return SpecificationEvaluator<T>.GetQuery(context.Set<T>().AsQueryable(), spec);
    }

    public async Task<T?> GetFirstOrDefaultAsync(ISpecification<T> spec)
    {
        return await ApplySpecification(spec).FirstOrDefaultAsync();

        //if (entity == null)
        //{
        //    throw new NotFoundException(typeof(T).Name, "No se encontró la Entidad con el Specification indicado");
        //}

        //return entity;
    }

    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> expression)
    {
        return await context.Set<T>().AsNoTracking().FirstOrDefaultAsync(expression);
    }

    public void Patch(T Entity, JsonPatchDocument model)
    {
        try
        {
            context.Set<T>();
            context.Entry(Entity).State = EntityState.Modified;
            model.ApplyTo(Entity);
        }
        catch (Exception ex)
        {
            throw new Exception($"No se pudo actualizar {Entity.GetType()}. Error: {ex.Message}");
        }

    }
}
