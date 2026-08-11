using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.SignIn;

public class SignInCommandValidator:AbstractValidator<SignInCommand>
{
    public SignInCommandValidator()
    {
        RuleFor(c => c.Login).NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .MaximumLength(30).WithErrorCode("Login character cannot be grater than 30!")
            .MaximumLength(30).WithErrorCode("Login character cannot be less or equal 0!"); 
        RuleFor(c => c.Password).NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .MaximumLength(30).WithErrorCode("Password character cannot be grater than 30!")
            .MaximumLength(30).WithErrorCode("Password character cannot be less or equal 0!"); ; 
    }
}