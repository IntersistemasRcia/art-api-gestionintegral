using core.Contracts;
using core.Models;
using core.Models.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using System.Collections;
using System.Data;

namespace core.Persistence;

public class UnitOfWork(
        APIArtDbContext context
        , IDataConnection connection
    ) : IUnitOfWork
{
    private Hashtable? repositories;

    private IDbContextTransaction? _transaction;

    public async Task<int> CommitAsync()
    {
        try
        {
            var ret = await context.SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }

            return ret;
        }
        catch
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
            throw; // Re-throw the exception after rolling back
        }
        finally
        {
            _transaction?.Dispose(); // Dispose the transaction
        }
    }

    public void Dispose()
    {
        context.Dispose();
    }

    public async Task BeginTransactionAsync()
    {
        _transaction = await context.Database.BeginTransactionAsync();
    }

    public IAsyncRepository<TEntity> Repository<TEntity>() where TEntity : BaseModel
    {
        repositories ??= [];

        var type = typeof(TEntity).Name;

        if (!repositories.ContainsKey(type))
        {
            var repositoryType = typeof(AsyncRepository<>);
            var repositoryInstance = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), context);
            repositories.Add(type, repositoryInstance);
        }

        return (IAsyncRepository<TEntity>)repositories[type];
    }

    public SqlConnection SqlConnection
    {
        get
        {
            return (SqlConnection)context.Database.GetDbConnection();
        }
    }

    public SqlConnection ARTAuthConnection
    {
        get
        {
            return connection.SQL(SqlInformation.ARTAuth);
        }
    }

    public IDbTransaction DbTransaction => _transaction.GetDbTransaction();

    public IDataConnection Connection => connection;
}
