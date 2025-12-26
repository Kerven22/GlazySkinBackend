using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public interface IGetUserStorage
{
    Task<UserDto> Execute(Guid userId, CancellationToken cancellationToken); 
}