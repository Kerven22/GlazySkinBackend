using FluentValidation;

namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public class AddProductToCartCommandValidator:AbstractValidator<AddProductToCartCommand>
{
    public AddProductToCartCommandValidator()
    {
        RuleFor(p => p.categoryId)
            .NotEmpty().WithErrorCode("categoryId is null")
            .NotEqual(Guid.Empty).WithErrorCode("categoryId is empty!"); 
        RuleFor(p => p.cartId)
            .NotEmpty().WithErrorCode("cartId is null")
            .NotEqual(Guid.Empty).WithErrorCode("cartId is empty!"); 
        RuleFor(p => p.productId)
            .NotEmpty().WithErrorCode("productId is null")
            .NotEqual(Guid.Empty).WithErrorCode("productId is empty!"); 
    }
}
