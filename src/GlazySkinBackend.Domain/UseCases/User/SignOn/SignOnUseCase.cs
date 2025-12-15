using FluentValidation;
using GlazySkin.Domain.Authentication;
using GlazySkin.Domain.UseCases.Cart;

namespace GlazySkin.Domain.UseCases.User.SignOn;

internal class SignOnUseCase(
    IValidator<SignOnCommand> _validator,
    IPasswordManager _passwordManager,
    IUnitOfWork _unitOfWork) :ISignOnUseCase
{
    public async Task<bool> Execute(SignOnCommand command, CancellationToken cancellationToken)
    {
            await _validator.ValidateAsync(command, cancellationToken);
            var(salt, password) = _passwordManager.GeneratePasswordParts(command.Password);
            
            await using var scope = await _unitOfWork.StartScope(cancellationToken);
            var createCartStorage = scope.GetStorage<ICreateCartStorage>();
            var signOnStorage = scope.GetStorage<ISignOnStorage>();
            var cartId = await createCartStorage.CreateCart(cancellationToken); 
            await signOnStorage.SignOn(command.Login, password, salt, command.FirstName, command.SecondName, command.Email,
                command.PhoneNumer, command.Age, cartId, cancellationToken);

            await scope.Commit(cancellationToken); 
            return true;
    }
}