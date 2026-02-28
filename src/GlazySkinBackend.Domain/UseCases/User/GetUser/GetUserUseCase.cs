using FluentValidation;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.GetUser;

internal class GetUserUseCase:IRequestHandler<GetUserQuery, UserDto>
{
    private readonly IValidator<GetUserQuery> _validator;
    private readonly IGetUserStorage _storage;
    public GetUserUseCase(
        IValidator<GetUserQuery> validator,
        IGetUserStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    public async Task<UserDto> Handle(GetUserQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);

        return await _storage.Execute(query.userId, cancellationToken); 
    }
}