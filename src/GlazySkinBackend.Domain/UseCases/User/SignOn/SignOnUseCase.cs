using FluentValidation;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.UseCases.Cart;
using GlazySkin.Domain.UseCases.User.GetUser;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignOn;

internal class SignOnUseCase(
    IValidator<SignOnCommand> _validator,
    IPasswordManager _passwordManager,
    IGetUserStorage _getUserStorage,
    IUnitOfWork _unitOfWork) :IRequestHandler<SignOnCommand, UserDto>
{
    public async Task<UserDto> Handle(SignOnCommand command, CancellationToken cancellationToken)
    {
            await _validator.ValidateAsync(command, cancellationToken);
            var(salt, password) = _passwordManager.GeneratePasswordParts(command.Password);
            
            await using var scope = await _unitOfWork.StartScope(cancellationToken);
            
            var createCartStorage = scope.GetStorage<ICreateCartStorage>();
            var signOnStorage = scope.GetStorage<ISignOnStorage>();
            
              if (await _getUserStorage.UserExists(command.Login, cancellationToken))
                throw new Exception($"User exist in database with login {command.Login}"); 
            
            var userDto = await signOnStorage.SignOn(command.Login, password, salt, command.FirstName, command.SecondName, command.Email,
                command.PhoneNumber, command.Age, cancellationToken);
             await createCartStorage.CreateCart( userDto.UserId, cancellationToken); 

            await scope.Commit(cancellationToken);
            return userDto; 
    }
}