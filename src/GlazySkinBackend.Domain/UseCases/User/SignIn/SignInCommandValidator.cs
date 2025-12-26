using FluentValidation;

namespace GlazySkin.Domain.UseCases.User.SignIn;

public class SignInCommandValidator:AbstractValidator<SignInCommand>
{
    public SignInCommandValidator()
    {
        
    }
}