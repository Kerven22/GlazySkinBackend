using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.User.SignOn;

public class SignOnCommandValidator:AbstractValidator<SignOnCommand>
{
    public SignOnCommandValidator()
    {
        RuleFor(c => c.Login).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(c => c.Password).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(c => c.FirstName).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(c => c.SecondName).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(c => c.Email).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(c => c.PhoneNumber).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.Age).GreaterThan(18).WithErrorCode("Age can not be equal or less than 0"); 
    }
}