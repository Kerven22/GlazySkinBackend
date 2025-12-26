
using GlazySkin.Domain.Authentication;

namespace GlazySkin.Domain.UseCases.User.SignIn;

public interface ISignInUseCase
{
    Task<(IIdentity identity, string token)> Execute(SignInCommand command, CancellationToken cancellationToken); 
}