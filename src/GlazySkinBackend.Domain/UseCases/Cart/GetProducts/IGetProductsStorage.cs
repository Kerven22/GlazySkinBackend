using GlazySkinBackend.Domain.Models;

namespace GlazySkin.Domain.UseCases.Cart.GetProducts;

public interface IGetProductsStorage
{
    Task<IEnumerable<ProductDto>> GetProductsFromCart(Guid cartProductId, CancellationToken cancellationToken); 
}