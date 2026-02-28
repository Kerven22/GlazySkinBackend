using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public class GetUserCommandValidator:AbstractValidator<GetUserQuery>
{
    public GetUserCommandValidator()
    {
        RuleFor(c => c.userId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }   
}