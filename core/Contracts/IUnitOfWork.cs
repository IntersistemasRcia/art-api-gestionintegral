using core.Models.Common;
using Microsoft.Data.SqlClient;
using System.Data;

namespace core.Contracts;

public interface IUnitOfWork : IDisposable
{   
    IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : BaseModel;

    Task<int> CommitAsync();

    Task BeginTransactionAsync();

    SqlConnection SqlConnection { get; }

    SqlConnection ARTAuthConnection { get; }

    IDbTransaction DbTransaction { get; }

    IDataConnection Connection { get; }
}
