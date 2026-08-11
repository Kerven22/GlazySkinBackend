using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.GetUsers;

internal class GetUsersQueryValidator:AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(q => q.Skip).GreaterThan(-1).WithErrorCode("skip cannot be less than 0");
        RuleFor(q => q.Take).GreaterThan(0).WithErrorCode("take cannot be less or equal than 0"); 
    }
}