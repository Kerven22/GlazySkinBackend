using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public interface IGetUserUseCase
{
    Task<UserDto> Execute(GetUserCommand command, CancellationToken cancellationToken); 
}