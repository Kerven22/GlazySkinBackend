using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public class CreateOrderCommandValidator:AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.ProductId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.UserId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}