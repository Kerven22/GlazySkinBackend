using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order.DeleteOreder;

internal class DeleteOrderCommandValidator:AbstractValidator<DeleteOrderCommand>
{
    public DeleteOrderCommandValidator()
    {
        RuleFor(c => c.OrderId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
        RuleFor(c => c.UserId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}