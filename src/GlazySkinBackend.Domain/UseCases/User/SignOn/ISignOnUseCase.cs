namespace GlazySkin.Domain.UseCases.User.SignOn;

public interface ISignOnUseCase
{
    Task<bool> Execute(SignOnCommand command, CancellationToken cancellationToken); 
}