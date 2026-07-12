using GlazySkin.Domain.Models;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.SignOn;

public interface ISignOnStorage:IStorage
{
    Task<UserDto> SignOn(string login, byte[] passwordHash, byte[] salt, string firstName, string secondName, string email,
        string phoneNumber, int Age, CancellationToken cancellationToken); 
}