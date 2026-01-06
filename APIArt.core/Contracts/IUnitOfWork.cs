using APIArt.core.Models.Common;
using Microsoft.Data.SqlClient;
using System.Data;
using System.Data.Common;

namespace APIArt.core.Contracts;

public interface IUnitOfWork : IDisposable
{   
    IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : BaseModel;

    Task<int> CommitAsync();

    Task BeginTransactionAsync();

    SqlConnection SqlConnection { get; }

    IDbTransaction DbTransaction { get; }
}
