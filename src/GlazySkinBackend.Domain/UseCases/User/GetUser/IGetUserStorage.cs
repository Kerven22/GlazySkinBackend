using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public interface IGetUserStorage
{
    Task<UserDto> GetUser(Guid userId, CancellationToken cancellationToken);
}

public static class GetUser
{
    public static Task<bool> UserExists(this IGetUserStorage userStorage, string login,
        CancellationToken cancellationToken)

    {
        throw new NotImplementedException();
    }
}