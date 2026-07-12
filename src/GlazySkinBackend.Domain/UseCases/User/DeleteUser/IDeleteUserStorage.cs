using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.DeleteUser;

public interface IDeleteUserStorage
{
    Task DeleteUser(UserDto user, CancellationToken cancellationToken);
}