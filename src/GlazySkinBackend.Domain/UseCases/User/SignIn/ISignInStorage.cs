namespace GlazySkin.Domain.UseCases.User.SignIn;

public interface ISignInStorage
{
    Task<RecognizedUser?> FindUser(string login, CancellationToken cancellationToken);
}