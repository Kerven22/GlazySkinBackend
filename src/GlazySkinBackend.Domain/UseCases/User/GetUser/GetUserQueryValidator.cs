using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.GetUser;

public class GetUserQueryValidator:AbstractValidator<GetUserQuery>
{
    public GetUserQueryValidator()
    {
        RuleFor(c => c.userId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }   
}