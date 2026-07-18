using FluentValidation;
using GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;
using MediatR;

namespace GlazySkin.Domain.UseCases.Cart.DeleteProductFromCart;

public class DeleteProductFromCartUseCase(
    IValidator<DeleteProductFromCartCommand> _validator,
    IGetProductFromCartStorage _getProductFromCart,
    IDeleteProductFromCartStorage _storage):IRequestHandler<DeleteProductFromCartCommand>
{
    public async Task Handle(DeleteProductFromCartCommand request, CancellationToken cancellationToken)
    {
        await _validator.ValidateAndThrowAsync(request, cancellationToken);

        var product = await _getProductFromCart.GetCartProduct(request.cartId, request.productId, cancellationToken);
        
        if (product == null) return;

        if (product.Quantity <= 0)
        {
            return;
        }
        
        if (product.Quantity > 1)
        {
            await _storage.DecrimentProductCount(request.cartId, request.productId, cancellationToken);
        }

        else
        {
            await _storage.DeleteProductFromCart(request.cartId, request.productId, cancellationToken);
        }

    }
}