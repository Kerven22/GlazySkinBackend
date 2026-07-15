using GlazySkin.Domain.Authentication;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignOut;

public class SignOutUseCase(IIdentityProvider identityProvider, ISignOutStorage _storage):IRequestHandler<SignOutCommand>
{
    public async Task Handle(SignOutCommand request, CancellationToken cancellationToken)
    {
        await _storage.RemoveSession(identityProvider.Current.UserId, cancellationToken); 
    }
}