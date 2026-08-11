using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.UpdateUser;

public interface IUpdateUserStorage
{
    Task<UserDto> UpdateUser(Guid userId, string firstName, string secondName, string email, string phoneNumber, int age,
        CancellationToken cancellationToken);
}