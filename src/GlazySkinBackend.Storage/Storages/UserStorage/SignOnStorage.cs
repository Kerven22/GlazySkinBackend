
using AutoMapper;
using GlazySkin.Domain.UseCases.User.SignOn;
using GlazySkinBackend.Domain.Models;
using GlazySkinBackend.Stroage.DbContexts;
using GlazySkinBackend.Stroage.Entities.Models;

namespace GlazySkinBackend.Storage.Storages.UserStorage;

internal class SignOnStorage(
    IGuidFactory _generatorGuid,
    IMomentProvider _momentProvider,
    IMapper _mapper,
    GlazySkinDbContext _dbContext):ISignOnStorage
{
    
    public async Task<UserDto> SignOn(string login, byte[] passwordHash, byte[] salt, string firstName, string secondName, string email,
        string phoneNumber, int age, CancellationToken cancellationToken)
    {
        var userId = _generatorGuid.Create;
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
            RegistredAt = _momentProvider.GetTime
        };
        await _dbContext.Users.AddAsync(user, cancellationToken);
        await _dbContext.SaveChangesAsync(cancellationToken);
        return _mapper.Map<UserDto>(user); 
    }
}