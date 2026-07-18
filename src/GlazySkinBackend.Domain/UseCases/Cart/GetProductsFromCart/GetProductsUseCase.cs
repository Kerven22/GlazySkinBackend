using FluentValidation;
using GlazySkin.Domain.Models;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;

public class GetProductsUseCase(
    IValidator<GetProductsCommand> _validator,
    IGetProductsFromCartStorage fromCartStorage):IRequestHandler<GetProductsCommand, IEnumerable<CartProductDto>>
{
    public async Task<IEnumerable<CartProductDto>> Handle(GetProductsCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        return await fromCartStorage.GetProductsFromCart(request.cartId, cancellationToken);
    }
}