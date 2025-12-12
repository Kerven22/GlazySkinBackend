using Microsoft.Extensions.Options;

namespace GlazySkin.Domain.Authentication;

internal class AuthenticationService:IAuthenticationService
{
    private readonly AuthenticationConfiguration _configuration;
    private readonly ISymmetricDecryptor _decryptor;
    
    public AuthenticationService(
        IOptions<AuthenticationConfiguration> options,
        ISymmetricDecryptor decryptor)
    {
        _configuration = options.Value;
        _decryptor = decryptor; 
    }
    
    public async Task<IIdentity> Authenticate(string token, CancellationToken cancellationToken)
    {
        var userIdString = await _decryptor.Decryptor(token,_configuration.Key, cancellationToken);
        //TODO: verify user identifire
        return new User(Guid.Parse(userIdString)); 
    }
}