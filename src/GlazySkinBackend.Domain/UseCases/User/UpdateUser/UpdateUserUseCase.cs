using FluentValidation;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.UpdateUser;

internal class UpdateUserUseCase:IUpdateUserUseCase
{
    private readonly IValidator<UpdateUserCommand> _validator;
    private readonly IUpdateUserStorage _storage;
    
    public UpdateUserUseCase(
        IValidator<UpdateUserCommand> validator,
        IUpdateUserStorage storage)
    {
        _validator = validator;
        _storage = storage;
    }
    
    public async Task<UserDto> Execute(UpdateUserCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken); 
        
        //TODO IntentionManager

       // Check userExist

       return await _storage.UpdateUser(command.UserId, command.FirstName, command.SecondName, command.Email,
           command.PhoneNumer, command.Adderss, command.Age, cancellationToken);


    }
}