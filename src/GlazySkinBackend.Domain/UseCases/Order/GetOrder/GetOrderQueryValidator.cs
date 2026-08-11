using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order;

public class GetOrderQueryValidator:AbstractValidator<GetOrderQuery>
{
    public GetOrderQueryValidator()
    {
        RuleFor(q => q.OderId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(q => q.userId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }
}