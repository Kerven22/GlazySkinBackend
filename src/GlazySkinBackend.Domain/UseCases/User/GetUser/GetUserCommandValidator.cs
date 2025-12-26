using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public class GetUserCommandValidator:AbstractValidator<GetUserCommand>
{
    public GetUserCommandValidator()
    {
        RuleFor(c => c.userId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }   
}