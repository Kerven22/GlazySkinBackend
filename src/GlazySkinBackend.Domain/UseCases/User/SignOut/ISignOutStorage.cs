using GlazySkin.Domain.Authentication;

namespace GlazySkin.Domain.UseCases.User.SignOut;

public interface ISignOutStorage
{
    Task RemoveSession(Guid sessionId, CancellationToken cancellationToken); 
}