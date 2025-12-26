namespace GlazySkin.Domain.UseCases.User.DeleteUser;

public interface IDeleteUserUseCase
{
    Task Execute(DeleteUserCommand command, CancellationToken cancellationToken);
}