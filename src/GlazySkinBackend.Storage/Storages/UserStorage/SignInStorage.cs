using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class SignInStorage:ISignInStorage
{
    private readonly GlazySkinDbContext _dbContext;
    private readonly IGuidFactory _guidFactory; 
    public SignInStorage(GlazySkinDbContext dbContext, IGuidFactory factory)
    {
        _guidFactory = factory; 
        _dbContext = dbContext;
    }
    public async Task<RecognizedUser?> FindUser(string login, CancellationToken cancellationToken)
    {
        return await _dbContext.Users
            .Where(u => u.Login == login)
            .Select(u => new RecognizedUser()
        {
            Id = u.UserId,
            PasswordHash = u.PasswordHash,
            Salt = u.Salt
        }).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Guid> CreateSession(Guid userId, DateTimeOffset creationMoment, CancellationToken cancellationToken)
    {
        var sesionId = _guidFactory.Create;
        Session session = new Session()
        {
            SessionId = sesionId,
            UserId = userId,
            ExpiredAt = creationMoment
        };
        await _dbContext.Sessions.AddAsync(session, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return sesionId; 
    }
}