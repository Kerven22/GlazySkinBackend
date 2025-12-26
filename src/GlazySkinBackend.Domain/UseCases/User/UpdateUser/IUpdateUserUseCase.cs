using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.UpdateUser;

public interface IUpdateUserUseCase
{
    Task<UserDto> Execute(UpdateUserCommand command, CancellationToken cancellationToken);
}