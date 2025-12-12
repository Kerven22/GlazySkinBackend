using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.Authentication;

public interface IAuthenticationService
{
    Task<IIdentity> Authenticate(string token, CancellationToken cancellationToken);
}