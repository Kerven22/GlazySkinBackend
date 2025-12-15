using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.SignOn;

public interface ISignOnStorage:IStorage
{
    Task SignOn(string login, byte[] passwordHash, byte[] salt, string firstName, string secondName, string email,
        string phoneNumber, int Age, Guid cartId, CancellationToken cancellationToken); 
}