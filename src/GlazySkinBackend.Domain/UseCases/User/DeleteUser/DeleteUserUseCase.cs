using FluentValidation;
using GlazySkin.Domain.UseCases.User.GetUser;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.DeleteUser;

internal class DeleteUserUseCase:IRequestHandler<DeleteUserCommand>
{
    private readonly IValidator<DeleteUserCommand> _validator;
    private readonly IDeleteUserStorage _storage;
    private readonly IGetUserStorage _getUsersStorage; 
    
    
    public DeleteUserUseCase(
        IValidator<DeleteUserCommand> validator,
        IGetUserStorage getUsersStorage,
        IDeleteUserStorage storage)
    {
        _validator = validator;
        _getUsersStorage = getUsersStorage; 
        _storage = storage; 
    }
    public async Task Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        //TODO IntentionManger
        var userDto = await _getUsersStorage.GetUser(command.UserId, cancellationToken); 
        // TODO check userDto not null 
        await _storage.DeleteUser(userDto, cancellationToken);
    }
}