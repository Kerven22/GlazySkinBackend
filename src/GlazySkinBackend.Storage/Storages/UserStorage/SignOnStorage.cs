using GlazySkin.Domain.Models;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Stroage.Storage.UserStorage;

internal class SignOnStorage(
    IGuidFactory _generatorGuid,
    IMomentProvider _momentProvider,
    GlazySkinDbContext _dbContext):ISignOnStorage
{
    
    public async Task SignOn(string login, byte[] passwordHash, byte[] salt, string firstName, string secondName, string email,
        string phoneNumber, int age, Guid cartId,CancellationToken cancellationToken)
    {
        var userId = _generatorGuid.Create();
        var user = new User()
        {
            UserId = userId,
            Login = login,
            PasswordHash = passwordHash,
            Salt = salt,
            FirstName = firstName,
            SecondName = secondName,
            Email = email,
            PhoneNumber = phoneNumber,
            Age = age,
            RegistredAt = _momentProvider.GetTime,
            CartId = cartId
        };
        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        
    }
}