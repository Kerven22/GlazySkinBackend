using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public interface IGetUserUseCase
{
    Task<UserDto> Execute(GetUserQuery qeury, CancellationToken cancellationToken); 
}