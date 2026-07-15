using GlazySkin.Domain.UseCases.User.SignOut;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class SignOutStorage(GlazySkinDbContext _dbContext):ISignOutStorage
{
    public async Task RemoveSession(Guid sessionId, CancellationToken cancellationToken)
    {
        var session = await _dbContext.Sessions.Where(s => s.SessionId == sessionId).FirstAsync(cancellationToken); 
        _dbContext.Sessions.Remove(session);
        await _dbContext.SaveChangesAsync(cancellationToken); 
    }
}