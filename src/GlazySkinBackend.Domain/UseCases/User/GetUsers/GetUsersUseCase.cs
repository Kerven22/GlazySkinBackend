using FluentValidation;
using GlazySkinBackend.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.User.GetUsers;

internal class GetUsersUseCase:IRequestHandler<GetUsersQuery, IEnumerable<UserDto>>
{
    private readonly IValidator<GetUsersQuery> _validator;
    private readonly IGetUsersStorage _storage;

    public GetUsersUseCase(IValidator<GetUsersQuery> validator,
        IGetUsersStorage storage)
    {
        _validator = validator;
        _storage = storage; 
    }
    
    public async Task<IEnumerable<UserDto>> Handle(GetUsersQuery query, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(query, cancellationToken);
        //TODO authorization IntentionManager
        return await _storage.GetUsers(query.Skip, query.Take, cancellationToken); 
    }
}