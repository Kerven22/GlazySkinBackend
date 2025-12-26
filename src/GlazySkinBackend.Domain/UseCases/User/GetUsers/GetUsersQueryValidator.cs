using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.GetUsers;

internal class GetUsersQueryValidator:AbstractValidator<GetUsersQuery>
{
    public GetUsersQueryValidator()
    {
        RuleFor(q => q.Skip).GreaterThan(0).WithErrorCode("skip can not be less than 0"); 
        RuleFor(q => q.Take).GreaterThan(0).WithErrorCode("skip can not be less than 0"); 
    }
}