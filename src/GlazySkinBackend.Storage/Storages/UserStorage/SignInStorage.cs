using GlazySkin.Domain.UseCases.User.SignIn;
using GlazySkinBackend.Stroage.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class SignInStorage:ISignInStorage
{
    private readonly GlazySkinDbContext _dbContext;
    public SignInStorage(GlazySkinDbContext dbContext)
    {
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
}