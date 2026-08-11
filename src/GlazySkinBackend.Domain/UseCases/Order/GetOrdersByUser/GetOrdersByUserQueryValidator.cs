using FluentValidation;
using GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByUser;

public class GetOrdersByUserQueryValidator:AbstractValidator<GetOrdersByUserQuery>
{
    public GetOrdersByUserQueryValidator()
    {
        RuleFor(q => q.userId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty); 
    }   
}