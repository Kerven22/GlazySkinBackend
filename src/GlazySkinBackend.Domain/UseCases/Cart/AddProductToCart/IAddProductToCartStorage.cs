using GlazySkin.Domain.Models;

namespace GlazySkin.Domain.UseCases.Cart.AddProductToCart;

public interface IAddProductToCartStorage
{
    Task<Guid> AddProduct(Guid cartId, Guid prodcutId, decimal price,  CancellationToken cancellationToken);

    Task<Guid> IncrementToExisingProduct(Guid cartId, Guid productId, decimal price, CancellationToken cancellationToken);
    
}