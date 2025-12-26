using GlazySkin.Domain;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.DependencyInjection;

namespace GlazySkinBackend.Storage.Storages;

internal class UnitOfWork(IServiceProvider serviceProvider):IUnitOfWork
{
    public async Task<IUnitOfWorkScope> StartScope(CancellationToken cancellationToken)
    {
        var scope = serviceProvider.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<GlazySkinDbContext>();
        var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        return new UnitOfWorkScope(scope, transaction); 
    }
    
    internal class UnitOfWorkScope(IServiceScope scope, IDbContextTransaction transaction):IUnitOfWorkScope
    {
        public TStorage GetStorage<TStorage>() where TStorage : IStorage=>
            scope.ServiceProvider.GetRequiredService<TStorage>(); 

        public Task Commit(CancellationToken cancellationToken)=>
            transaction.CommitAsync(cancellationToken);
        
        
        public async ValueTask DisposeAsync()
        {
            if (scope is IAsyncDisposable serviceScopeAsyncDisposable)
                await serviceScopeAsyncDisposable.DisposeAsync();
            else
                scope.Dispose();
            await transaction.DisposeAsync();
        }

    }
}