using FluentValidation;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.UseCases.Cart;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.SignOn;

internal class SignOnUseCase(
    IValidator<SignOnCommand> _validator,
    IPasswordManager _passwordManager,
    IUnitOfWork _unitOfWork) :IRequestHandler<SignOnCommand, UserDto>
{
    public async Task<UserDto> Handle(SignOnCommand command, CancellationToken cancellationToken)
    {
            await _validator.ValidateAsync(command, cancellationToken);
            var(salt, password) = _passwordManager.GeneratePasswordParts(command.Password);
            
            await using var scope = await _unitOfWork.StartScope(cancellationToken);
            
            var createCartStorage = scope.GetStorage<ICreateCartStorage>();
            var signOnStorage = scope.GetStorage<ISignOnStorage>();
            
            var userDto = await signOnStorage.SignOn(command.Login, password, salt, command.FirstName, command.SecondName, command.Email,
                command.PhoneNumber, command.Age, cancellationToken);
             await createCartStorage.CreateCart( userDto.UserId, cancellationToken); 

            await scope.Commit(cancellationToken);
            return userDto; 
    }
}