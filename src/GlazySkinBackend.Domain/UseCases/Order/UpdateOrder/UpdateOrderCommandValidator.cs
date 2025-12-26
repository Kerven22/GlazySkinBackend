using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order.UpdateOrder;

internal class UpdateOrderCommandValidator:AbstractValidator<UpdateOrderCommand>
{
    public UpdateOrderCommandValidator()
    {
        RuleFor(c => c.OrderId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.CategoryId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.ProductId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.UserId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}