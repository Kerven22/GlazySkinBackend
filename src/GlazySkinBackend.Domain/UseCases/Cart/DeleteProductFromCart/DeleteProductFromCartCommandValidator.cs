using FluentValidation;

namespace GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;

public class DeleteProductFromCartCommandValidator:AbstractValidator<DeleteProductFromCartCommand>
{
    public DeleteProductFromCartCommandValidator()
    {
        RuleFor(c => c.cartId).NotEmpty().WithErrorCode("cartId is null!")
            .NotNull().WithErrorCode("cartId is empty!"); 
        RuleFor(c=>c.productId).NotEmpty().WithErrorCode("productId is null!")
            .NotNull().WithErrorCode("productId is empty!");
    }
}   