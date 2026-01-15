using GlazySkin.Domain.Authentication;
using GlazySkinBackend.Authentication;

namespace GlazySkinBackend.Middleware;

public class AuthenticationMiddleware
{
    private readonly RequestDelegate _next;

    public AuthenticationMiddleware(RequestDelegate _next)
    {
        this._next = _next;
    }

    public async Task InvokeAsync(
        HttpContext context,
        IAuthTokenStorage tokenStorage,
        IIdentitySetter identitySetter,
        IAuthenticationService authenticationService,
        CancellationToken cancellationToken)
    {
        var identity = tokenStorage.TryExtract(context, out var authToken)
            ? await authenticationService.Authenticate(authToken, cancellationToken)
            : User.Guest;
        
        identitySetter.Current = identity; 
    }
}