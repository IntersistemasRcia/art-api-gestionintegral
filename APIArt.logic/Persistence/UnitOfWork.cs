using APIArt.core.Contracts;
using APIArt.core.Models;
using APIArt.core.Models.Common;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Configuration;
using System.Collections;

namespace APIArt.logic.Persistence;

public class UnitOfWork : IUnitOfWork
{
    private readonly APIArtDbContext context;
    private Hashtable repositories;
    private IConfiguration configuration;
    private readonly IServiceProvider serviceProvider;

    public UnitOfWork(APIArtDbContext context, IConfiguration configuration, IServiceProvider serviceProvider)
    {
        this.context = context;
        this.configuration = configuration;
        this.serviceProvider = serviceProvider;
    }
    
    public APIArtDbContext APIArtDbContext => context;

    public async Task<int> CommitAsync()
    {
        return await context.SaveChangesAsync();
    }

    public void Dispose()
    {
        context.Dispose();
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        //return new EntityDatabaseTransaction(context);
        return await context.Database.BeginTransactionAsync();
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
}
