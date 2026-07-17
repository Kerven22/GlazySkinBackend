using GlazySkin.Domain;
using GlazySkinBackend.Stroage.DbContexts;

namespace GlazySkinBackend.Storage.Storages;

internal class SaveChangesStorageAsync(GlazySkinDbContext _dbContext):ISaveChangesStorageAsync
{
    public async Task SaveCahnges(CancellationToken cancellationToken)
    {
        await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}