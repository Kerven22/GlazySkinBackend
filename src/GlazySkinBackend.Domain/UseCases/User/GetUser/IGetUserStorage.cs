using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public interface IGetUserStorage
{
    Task<UserDto> GetUser(Guid userId, CancellationToken cancellationToken); 
}