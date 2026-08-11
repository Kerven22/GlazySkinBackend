using FluentValidation;
using GlazySkin.Domain.UseCases.Exceptions;

namespace GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;

public class GetProductsCommandValidator:AbstractValidator<GetProductsCommand>
{
    public GetProductsCommandValidator()
    {
        RuleFor(q => q.cartId).NotEmpty().WithErrorCode(ValidationErrorCode.Empty);
    }
}