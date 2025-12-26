using FluentValidation;
using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.User.GetUser;

internal class GetUserUseCase:IGetUserUseCase
{
    private readonly IValidator<GetUserCommand> _validator;
    private readonly IGetUserStorage _storage;
    public GetUserUseCase(
        IValidator<GetUserCommand> validator,
        IGetUserStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    public async Task<UserDto> Execute(GetUserCommand command, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(command, cancellationToken);
        throw new NotImplementedException();
    }
}