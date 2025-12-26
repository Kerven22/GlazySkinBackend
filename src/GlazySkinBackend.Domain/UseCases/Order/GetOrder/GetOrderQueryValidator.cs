using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order;

internal class GetOrderQueryValidator:AbstractValidator<GetOrderQuery>
{
    public GetOrderQueryValidator()
    {
        RuleFor(q => q.UserId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
        RuleFor(q => q.OderId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }
}