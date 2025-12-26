using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUsers;

public interface IGetUsersStorage
{
    Task<IEnumerable<UserDto>> GetUsers(int skip, int take, CancellationToken cancellationToken); 
}