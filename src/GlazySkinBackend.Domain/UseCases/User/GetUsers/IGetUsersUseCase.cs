using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUsers;

public interface IGetUsersUseCase
{
    Task<IEnumerable<UserDto>> Execute(GetUsersQuery query, CancellationToken cancellationToken); 
}