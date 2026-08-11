using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByPeriod;

public class GetOrdersByPeriodQueryValidator:AbstractValidator<GetOrdersByPeriodQuery>
{
    public GetOrdersByPeriodQueryValidator()
    {
        RuleFor(q => q.StartDate)
            .NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .LessThanOrEqualTo(q => q.EndDate).WithErrorCode("StartDate should be greater than end date!");
        RuleFor(q => q.EndDate)
            .NotEmpty().WithErrorCode(ValidationErrorCode.Empty)
            .GreaterThanOrEqualTo(q => q.StartDate).WithErrorCode("EndDate should be less than end date!"); 
    }
}