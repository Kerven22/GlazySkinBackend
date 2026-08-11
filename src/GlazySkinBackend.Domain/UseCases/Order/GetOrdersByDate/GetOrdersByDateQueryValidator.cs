using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Category.Order.GetOrdersByDate;

public class GetOrdersByDateQueryValidator:AbstractValidator<GetOrdersByDateQuery>
{
    public GetOrdersByDateQueryValidator()
    {
        RuleFor(q => q.date)
            .NotEmpty()
            .WithErrorCode(ValidationErrorCode.Empty)
            .GreaterThan(new DateTimeOffset(DateTimeOffset.UtcNow.Year, 1, 1, 0, 0, 0, TimeSpan.Zero))
            .WithErrorCode("Date cannot be less than 1 january  2026 year!"); 

    }
}