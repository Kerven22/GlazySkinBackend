using FluentValidation;
using GlazySkin.Domain.Authentication;
using MediatR;
using Microsoft.Extensions.Options;

namespace GlazySkin.Domain.UseCases.User.SignIn;

internal class SignInUseCase(
    IValidator<SignInCommand> _validator,
    IPasswordManager _passwordManager,
    ISymmetricEncryptor _encryptor,
    IOptions<AuthenticationConfiguration> _options,
    ISignInStorage _signInStorage):IRequestHandler<SignInCommand, (IIdentity, string)>
{
    private readonly AuthenticationConfiguration _configuration = _options.Value; 
    public async Task<(IIdentity, string)> Handle(SignInCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAsync(command, cancellationToken);
        
        var recognizedUser = await _signInStorage.FindUser(command.Login, cancellationToken);
        if (recognizedUser is null)
            throw new Exception("Login isn't correct"); //TODO recognized user exception

        var passwordMatches =
            _passwordManager.ComparePasswords(command.Password, recognizedUser.Salt, recognizedUser.PasswordHash);
        
        if (!passwordMatches)
            throw new Exception("Password isn't correct");   //TODO password isn't correct exception

        var sessionId = await _signInStorage.CreateSession(recognizedUser.Id, DateTimeOffset.Now+TimeSpan.FromHours(1), cancellationToken);

        var token = await _encryptor.Encrypt(sessionId.ToString(), _configuration.Key, cancellationToken);

        return (new Authentication.User(recognizedUser.Id, Guid.Empty), token);
    }
}