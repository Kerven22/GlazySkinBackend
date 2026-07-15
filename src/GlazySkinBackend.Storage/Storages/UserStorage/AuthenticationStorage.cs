using GlazySkin.Domain.Authentication;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class AuthenticationStorage(GlazySkinDbContext _dbContext):IAuthenticationStorage
{
    public async Task<Session?> FindSession(Guid sessionId, CancellationToken cancellationToken)
    {
        return await _dbContext.Sessions.Select(s => new Session()
        {
            UserId = s.UserId,
            ExpiresAt = s.ExpiredAt
        }).FirstOrDefaultAsync(cancellationToken); 
    }
}