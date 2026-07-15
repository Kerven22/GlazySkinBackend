namespace GlazySkin.Domain.UseCases.User.SignIn;

public interface ISignInStorage
{
    Task<RecognizedUser?> FindUser(string login, CancellationToken cancellationToken);

    Task<Guid> CreateSession(Guid userId, DateTimeOffset creationMoment, CancellationToken cancellationToken); 
}