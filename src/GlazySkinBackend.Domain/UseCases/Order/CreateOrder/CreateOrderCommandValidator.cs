using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Order.CreateOrder;

public class CreateOrderCommandValidator:AbstractValidator<CreateOrderCommand>
{
    public CreateOrderCommandValidator()
    {
        RuleFor(c => c.UserId).NotEmpty().WithErrorCode("UserId is empty or null!");

        RuleFor(c => c.Items)
            .NotNull().WithErrorCode("Items list cannot be null!")
            .NotEmpty().WithErrorCode("Items list cannot be empty!");

        RuleForEach(c => c.Items)
            .SetValidator(new CreateOrderItemCommandValidator()); 
    }
}

public class CreateOrderItemCommandValidator : AbstractValidator<CreateOrderItemCommand>
{
    public CreateOrderItemCommandValidator()
    {
        RuleFor(c => c.ProductId).NotEmpty().WithErrorCode("ProductId cannot be epmty or null");
        RuleFor(c => c.Quantity).GreaterThan(0).WithErrorCode("Quantity must be  greater than 0!"); 
    }
}