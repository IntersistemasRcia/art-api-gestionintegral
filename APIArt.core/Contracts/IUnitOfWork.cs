using APIArt.core.Models.Common;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace APIArt.core.Contracts;

public interface IUnitOfWork : IDisposable
{   
    IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : BaseModel;

    Task<int> CommitAsync();

    Task BeginTransactionAsync();
}
