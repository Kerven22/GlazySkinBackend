using System.Security.Cryptography;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace GlazySkin.Domain.Authentication;

internal class AuthenticationService:IAuthenticationService
{
    private readonly AuthenticationConfiguration _configuration;
    private readonly IAuthenticationStorage _storage;
    private ILogger<AuthenticationService> _logger;
    private readonly ISymmetricDecryptor _decryptor;
    
    public AuthenticationService(
        IOptions<AuthenticationConfiguration> options,
        IAuthenticationStorage storage, 
        ISymmetricDecryptor decryptor, 
        ILogger<AuthenticationService> logger)
    {
        _configuration = options.Value;
        _storage = storage; 
        _decryptor = decryptor;
        _logger = logger;
    }
    
    public async Task<IIdentity> Authenticate(string token, CancellationToken cancellationToken)
    {
        string sessionIdStrign; 
        try
        {
            sessionIdStrign = await _decryptor.Decryptor(token,_configuration.Key, cancellationToken);
            
        }
        catch (CryptographicException e)
        {
            _logger.LogWarning(e,"Cannot decrypt auth token, maybe someone is trying to forge it");
            return User.Guest;
        }

        if (!Guid.TryParse(sessionIdStrign, out var sessionId))
        {
            return User.Guest;
        }

        var session = await _storage.FindSession(sessionId, cancellationToken);

     
        if (session is null)
        {
            return User.Guest;
        }

        if (session.ExpiresAt < DateTimeOffset.UtcNow)
        {
            return User.Guest;
        }

        return new User(session.UserId, sessionId); 
    }
}