using FluentValidation;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.DeleteUser;

internal class DeleteUserUseCase:IRequestHandler<DeleteUserCommand>
{
    private readonly IValidator<DeleteUserCommand> _validator;
    private readonly IDeleteUserStorage _storage;
    
    public DeleteUserUseCase(
        IValidator<DeleteUserCommand> validator,
        IDeleteUserStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    public async Task Handle(DeleteUserCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        //TODO IntentionManger
        //TODO check user exists
        await _storage.DeleteUser(command.UserId, cancellationToken);
    }
}