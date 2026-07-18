using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.UseCases.Cart.GetProdcutFromCart;

public interface IGetProductFromCartStorage
{
    Task<CartProductDto?> GetCartProduct(Guid cartId, Guid productId, CancellationToken cancellationToken); 
}