using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Models.Common;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System.Collections;
using System.Data;

namespace APIArt.logic.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly APIArtDbContext context;    
    private Hashtable repositories;
    private IConfiguration configuration;
    private readonly IServiceProvider serviceProvider;

    private IDbContextTransaction _transaction;

    public UnitOfWork(APIArtDbContext context, IConfiguration configuration, IServiceProvider serviceProvider)
    {
        this.context = context;
        this.configuration = configuration;
        this.serviceProvider = serviceProvider;
    }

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
        if (repositories == null)
        {
            repositories = new Hashtable();
        }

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

    public IDbTransaction DbTransaction
    {
        get
        {
            return _transaction?.GetDbTransaction();
        }
    }
}
