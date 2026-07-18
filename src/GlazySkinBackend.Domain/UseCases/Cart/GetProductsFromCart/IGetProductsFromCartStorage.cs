using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.UseCases.Cart.GetProductsFromCart;

public interface IGetProductsFromCartStorage
{
    Task<IEnumerable<CartProductDto>> GetProductsFromCart(Guid cartProductId, CancellationToken cancellationToken); 
}